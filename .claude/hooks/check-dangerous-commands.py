#!/usr/bin/env python3
"""
Hook: check-dangerous-commands
Triggered: PreToolUse (before Bash or PowerShell)

Blocks shell commands that can lose work, reach production, or skip a safety check:
  - git: force push, push to main/master, push --all/--mirror/--delete, --no-verify
    (and `commit -n`), reset --hard, clean -f, discarding the whole working tree,
    switch/checkout --force, stash drop/clear, history rewrites, reflog expiry, and
    changing core.hooksPath.
  - git branch -D / worktree remove when the branch tip is on no remote and not in
    origin/main. Every removal is logged to .claude/logs/branch-removals.log first,
    so a lost commit can be restored with `git branch <name> <sha>`.
  - remote access: ssh, scp, sftp, rsync and PowerShell remoting. Claude never
    connects to the VPS; Roel runs those commands himself.
  - GitHub actions on Roel's behalf: gh pr merge/comment/review, gh issue
    create/comment, gh secret/variable, gh workflow run, gh release, gh repo delete,
    and gh api calls that write.
  - dotnet nuget push/delete.
  - a recursive delete of /, ~, a drive root, the repo root or its parent.

It fails open: a command it cannot parse is allowed, because a guard that blocks
commands it does not understand gets switched off. The permission rules in
.claude/settings.json are the second layer.

Exit 0 = pass
Exit 2 = block
"""

import json
import os
import re
import shlex
import subprocess
import sys
from datetime import datetime, timezone

# Force UTF-8 and print to stderr; see check-hardcoded-secrets.py for why.
try:
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stderr.reconfigure(encoding="utf-8")
except Exception:
    pass
sys.stdout = sys.stderr

LOG_RELATIVE_PATH = os.path.join(".claude", "logs", "branch-removals.log")
PROTECTED_BRANCHES = {"main", "master"}
SEPARATOR_TOKENS = {";", "&", "&&", "|", "||", "|&", ";;"}
WRAPPER_COMMANDS = {"sudo", "command", "env", "time", "nohup", "exec", "xargs"}
REMOTE_ACCESS_COMMANDS = {"ssh", "scp", "sftp", "rsync", "plink", "pscp", "psftp", "putty", "mosh", "winscp"}
POWERSHELL_REMOTING = {"enter-pssession", "new-pssession"}
POWERSHELL_REMOTE_PARAMETERS = {"-computername", "-hostname", "-session", "-tosession", "-fromsession", "-cn"}
RECURSIVE_DELETE_COMMANDS = {"rm", "remove-item", "ri", "rmdir", "rd", "del", "erase"}


def git(args: list[str], cwd: str | None = None) -> str | None:
    """Runs a git command and returns its trimmed stdout, or None on any failure."""
    try:
        result = subprocess.run(["git"] + args, cwd=cwd, capture_output=True, text=True, timeout=15)
    except Exception:
        return None
    if result.returncode != 0:
        return None
    return result.stdout.strip()


def to_native_path(path: str) -> str:
    """Turns a Git Bash path such as /c/Dev/x into c:/Dev/x on Windows."""
    match = re.match(r"^/([a-zA-Z])(/.*)?$", path)
    if os.name == "nt" and match:
        return f"{match.group(1)}:{match.group(2) or '/'}"
    return path


def normalize(path: str) -> str:
    path = to_native_path(path.strip().strip("\"'")).replace("\\", "/")
    if len(path) > 1:
        path = path.rstrip("/")
    return path.lower()


def split_segments(command: str, posix: bool) -> list[list[str]]:
    """Splits a command line into simple commands, each a list of tokens."""
    text = command.replace("\r\n", "\n").replace("\n", " ; ")
    lexer = shlex.shlex(text, posix=posix, punctuation_chars=";&|")
    lexer.whitespace_split = True
    lexer.commenters = ""
    tokens = list(lexer)

    segments: list[list[str]] = [[]]
    for token in tokens:
        if token in SEPARATOR_TOKENS:
            segments.append([])
        else:
            segments[-1].append(token if posix else token.strip("\"'"))
    return [segment for segment in segments if segment]


def command_name(token: str) -> str:
    token = token.lstrip("$({`").strip("\"'")
    name = os.path.basename(token.replace("\\", "/")).lower()
    return name[:-4] if name.endswith(".exe") else name


def strip_prefixes(tokens: list[str]) -> list[str]:
    """Drops `VAR=value` assignments and wrappers such as sudo or env."""
    index = 0
    while index < len(tokens):
        token = tokens[index]
        if re.match(r"^[A-Za-z_][A-Za-z0-9_]*=", token) or command_name(token) in WRAPPER_COMMANDS:
            index += 1
            continue
        break
    return tokens[index:]


def short_flags(args: list[str]) -> str:
    """Returns every letter used in single-dash flag groups, such as -fd or -xdf."""
    return "".join(arg[1:] for arg in args if re.match(r"^-[A-Za-z]+$", arg))


def current_branch(repo_dir: str | None) -> str | None:
    return git(["rev-parse", "--abbrev-ref", "HEAD"], cwd=repo_dir)


def check_push(args: list[str], repo_dir: str | None) -> str | None:
    flags = [arg for arg in args if arg.startswith("-")]
    positional = [arg for arg in args if not arg.startswith("-")]
    letters = short_flags(flags)

    if "f" in letters or any(flag.startswith("--force") for flag in flags):
        return "force push"
    if "d" in letters or any(flag in ("--delete", "--mirror", "--all", "--prune") for flag in flags):
        return "push with --delete/--mirror/--all/--prune"
    if "--no-verify" in flags:
        return "push with --no-verify"

    refspecs = positional[1:]
    branch = current_branch(repo_dir)
    if not refspecs and branch in PROTECTED_BRANCHES:
        return f"push while on {branch}"
    for refspec in refspecs:
        if refspec.startswith("+"):
            return "force push (+refspec)"
        if refspec.startswith(":"):
            return "delete a remote branch (:refspec)"
        destination = refspec.split(":")[-1].removeprefix("refs/heads/")
        if destination == "HEAD":
            destination = branch or ""
        if destination in PROTECTED_BRANCHES:
            return f"push to {destination}"
    return None


def check_commit(args: list[str]) -> str | None:
    if "--no-verify" in args:
        return "commit with --no-verify"
    for arg in args:
        if not re.match(r"^-[A-Za-z]+$", arg):
            continue
        letters = arg[1:]
        # Letters after a flag that takes a value (-m, -F, -C, -c, -t) belong to that value.
        cut = min((letters.index(flag) for flag in "mFCct" if flag in letters), default=len(letters))
        if "n" in letters[:cut]:
            return "commit -n (skips hooks)"
    return None


def resolve_removal(kind: str, target: str, repo_dir: str | None) -> tuple[str | None, str | None, str | None]:
    if kind == "worktree":
        worktree = to_native_path(target)
        return git(["rev-parse", "--abbrev-ref", "HEAD"], cwd=worktree), git(["rev-parse", "HEAD"], cwd=worktree), repo_dir
    return target, git(["rev-parse", target], cwd=repo_dir), repo_dir


def log_removal(kind: str, target: str, branch: str | None, tip: str | None, command: str) -> None:
    try:
        project_dir = os.environ.get("CLAUDE_PROJECT_DIR") or os.getcwd()
        log_path = os.path.join(project_dir, LOG_RELATIVE_PATH)
        os.makedirs(os.path.dirname(log_path), exist_ok=True)
        stamp = datetime.now(timezone.utc).isoformat(timespec="seconds")
        with open(log_path, "a", encoding="utf-8") as log_file:
            log_file.write(f"{stamp}\t{kind}\t{target}\t{branch or '?'}\t{tip or '?'}\t{command.strip()[:300]}\n")
    except Exception:
        pass


def check_removal(kind: str, target: str, repo_dir: str | None, command: str) -> str | None:
    branch, tip, cwd = resolve_removal(kind, target, repo_dir)
    log_removal(kind, target, branch, tip, command)
    if not branch or not tip or branch == "HEAD":
        return None
    if git(["merge-base", "--is-ancestor", tip, "origin/main"], cwd=cwd) is not None:
        return None
    if git(["branch", "-r", "--contains", tip], cwd=cwd):
        return None
    return (f"delete {kind} '{target}': branch {branch} at {tip} is on no remote and not in origin/main "
            f"(logged in {LOG_RELATIVE_PATH}; restore with `git branch {branch} {tip}`)")


def check_git(tokens: list[str], repo_dir: str | None, command: str) -> str | None:
    index = 1
    while index < len(tokens):
        token = tokens[index]
        if token in ("-C", "-c", "--git-dir", "--work-tree", "--namespace"):
            if token == "-C" and index + 1 < len(tokens):
                repo_dir = to_native_path(tokens[index + 1])
            index += 2
            continue
        if token.startswith("-"):
            index += 1
            continue
        break
    if index >= len(tokens):
        return None

    subcommand, args = tokens[index], tokens[index + 1:]
    lowered = [arg.lower() for arg in args]

    if "--no-verify" in args and subcommand != "push":
        return f"git {subcommand} --no-verify"
    if subcommand == "push":
        return check_push(args, repo_dir)
    if subcommand == "commit":
        return check_commit(args)
    if subcommand == "reset" and "--hard" in args:
        return "git reset --hard"
    if subcommand == "clean" and ("f" in short_flags(args) or "--force" in args):
        return "git clean -f"
    if subcommand in ("checkout", "switch") and (
            "f" in short_flags(args) or "--force" in args or "--discard-changes" in args):
        return f"git {subcommand} --force"
    if subcommand in ("checkout", "restore"):
        staged_only = subcommand == "restore" and ("--staged" in args or "-S" in args) and "--worktree" not in args
        if not staged_only and any(arg in (".", "*", ":/", ":/*", "./") for arg in args):
            return f"git {subcommand} of the whole working tree"
    if subcommand == "stash" and args and args[0] in ("drop", "clear"):
        return f"git stash {args[0]}"
    if subcommand in ("filter-branch", "filter-repo", "replace"):
        return f"git {subcommand} (history rewrite)"
    if subcommand == "reflog" and args and args[0] in ("expire", "delete"):
        return f"git reflog {args[0]}"
    if subcommand == "gc" and any(arg.startswith("--prune=") and arg != "--prune=2.weeks.ago" for arg in args):
        return "git gc --prune"
    if subcommand == "update-ref" and "-d" in args:
        return "git update-ref -d"
    if subcommand == "config" and "core.hookspath" in lowered:
        return "changing core.hooksPath"
    if subcommand == "branch" and any(arg in ("-D", "-d", "--delete") for arg in args):
        for arg in args:
            if not arg.startswith("-"):
                return check_removal("branch", arg, repo_dir, command)
    if subcommand == "worktree" and args[:1] == ["remove"]:
        for arg in args[1:]:
            if not arg.startswith("-"):
                return check_removal("worktree", arg, repo_dir, command)
    return None


def check_gh(args: list[str]) -> str | None:
    if len(args) < 1:
        return None
    group, action = args[0], (args[1] if len(args) > 1 else "")
    blocked = {
        ("pr", "merge"), ("pr", "comment"), ("pr", "review"), ("pr", "close"),
        ("issue", "create"), ("issue", "comment"), ("issue", "close"),
        ("workflow", "run"), ("workflow", "enable"), ("workflow", "disable"),
        ("repo", "delete"), ("repo", "archive"), ("repo", "rename"), ("repo", "edit"),
    }
    if (group, action) in blocked:
        return f"gh {group} {action} (acts on GitHub on Roel's behalf)"
    if group in ("secret", "variable", "ruleset"):
        return f"gh {group} (changes repository security settings)"
    if group == "release" and action not in ("list", "view", "download"):
        return f"gh release {action}"
    if group == "api":
        lowered = [arg.lower() for arg in args]
        writes = any(arg in ("-f", "-F", "--field", "--raw-field", "--input") for arg in args)
        for index, arg in enumerate(lowered):
            if arg in ("-x", "--method") and index + 1 < len(lowered) and lowered[index + 1] != "get":
                writes = True
            if arg.startswith("--method=") and arg != "--method=get":
                writes = True
        if writes:
            return "gh api call that writes"
    return None


def check_recursive_delete(name: str, args: list[str], repo_dir: str | None) -> str | None:
    lowered = [arg.lower() for arg in args]
    if name == "rm":
        recursive = "r" in short_flags(args).lower() or "--recursive" in lowered
    else:
        recursive = any(arg.startswith("-r") and "-recurse".startswith(arg) for arg in lowered) or name in ("rmdir", "rd")
    if not recursive:
        return None

    project_dir = normalize(repo_dir or os.environ.get("CLAUDE_PROJECT_DIR") or os.getcwd())
    parent_dir = normalize(os.path.dirname(project_dir)) if project_dir else ""
    home_dir = normalize(os.path.expanduser("~"))
    dangerous = {"/", "/*", "~", "~/*", "$home", "${home}", "$env:userprofile", "..", ".", "*", "./*", "../*",
                 project_dir, parent_dir, home_dir}
    for arg in args:
        if arg.startswith("-"):
            continue
        target = normalize(arg)
        if target in dangerous or re.match(r"^[a-z]:/?\*?$", target):
            return f"recursive delete of '{arg}'"
    return None


def check_segment(tokens: list[str], repo_dir: str | None, command: str) -> tuple[str | None, str | None]:
    """Returns (violation, new working directory) for one simple command."""
    tokens = strip_prefixes(tokens)
    if not tokens:
        return None, repo_dir

    name, args = command_name(tokens[0]), tokens[1:]

    if name in ("cd", "set-location", "sl", "pushd", "chdir") and args:
        return None, to_native_path(args[-1].strip("\"'"))
    if name == "git":
        return check_git(tokens, repo_dir, command), repo_dir
    if name in REMOTE_ACCESS_COMMANDS:
        return f"{name} (Claude never connects to the VPS; Roel runs this himself)", repo_dir
    if name in POWERSHELL_REMOTING:
        return f"{name} (PowerShell remoting)", repo_dir
    if name in ("invoke-command", "icm", "copy-item", "cp", "copy") and any(
            arg.lower() in POWERSHELL_REMOTE_PARAMETERS for arg in args):
        return f"{name} to a remote computer", repo_dir
    if name == "gh":
        return check_gh(args), repo_dir
    if name == "dotnet" and len(args) >= 2 and args[0] == "nuget" and args[1] in ("push", "delete"):
        return f"dotnet nuget {args[1]}", repo_dir
    if name in RECURSIVE_DELETE_COMMANDS:
        return check_recursive_delete(name, args, repo_dir), repo_dir
    return None, repo_dir


def main() -> None:
    try:
        payload = json.load(sys.stdin)
    except Exception:
        sys.exit(0)

    tool_name = payload.get("tool_name")
    if tool_name not in ("Bash", "PowerShell"):
        sys.exit(0)

    command = (payload.get("tool_input") or {}).get("command") or ""
    if not command.strip():
        sys.exit(0)

    try:
        segments = split_segments(command, posix=tool_name == "Bash")
    except ValueError:
        sys.exit(0)

    repo_dir = payload.get("cwd") or None
    violations = []
    for tokens in segments:
        violation, repo_dir = check_segment(tokens, repo_dir, command)
        if violation:
            violations.append(violation)

    if not violations:
        sys.exit(0)

    print("🔴 BLOCKED: dangerous command (CLAUDE.md hard rules)")
    print("")
    for violation in violations:
        print(f"  - {violation}")
    print("")
    print("This command can lose work, reach production, or skip a safety check.")
    print("Ask Roel first. If it is really needed, Roel runs it himself in his own terminal.")
    print("Never rewrite the command to get around this hook.")
    sys.exit(2)


if __name__ == "__main__":
    main()
