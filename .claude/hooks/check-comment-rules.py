#!/usr/bin/env python3
"""
Hook: check-comment-rules
Triggered: PreToolUse (before Write or Edit)

Enforces the comment rules in .claude/guardrails/standards.md and the word list in
.claude/guardrails/writing-style.md:
  - Rule 6: no commented-out code. Git keeps the history.
  - Rule 7: comments describe the current state, not changes ("Added to support X",
            "Was previously Y", "Refactored to ...").
  - Rule 8: no issue or PR references (#12, PR 34, GitHub issue URLs) and no
            references to Claude or its tooling in source.
  - Writing style: formal words that have a plain replacement (utilise, leverage, ...).

It scans only the text INSIDE comments, never code or string literals, and uses
narrow patterns, because a PreToolUse hook BLOCKS the write. Judging whether a
comment is useful at all is left to review.

Exit 0 = pass
Exit 2 = block (Claude sees the message on stderr and rewrites the comment)
"""

import json
import re
import sys

# Force UTF-8 and print to stderr; see check-hardcoded-secrets.py for why.
try:
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stderr.reconfigure(encoding="utf-8")
except Exception:
    pass
sys.stdout = sys.stderr

SOURCE_EXTENSIONS = (".cs", ".razor", ".css")

# Rule 7: past-tense change narration. Present-tense descriptions such as
# "Removes the item" or "Returns the updated list" do not match.
RULE_7 = [
    (re.compile(r"\bpreviously\b", re.I), "previously"),
    (re.compile(r"\bused to\b", re.I), "used to"),
    (re.compile(r"\bwas (?:previously|formerly|originally)\b", re.I), "was previously/formerly"),
    (re.compile(r"\bformerly\b", re.I), "formerly"),
    (re.compile(r"\bno longer\b", re.I), "no longer"),
    (re.compile(r"\brenamed\b", re.I), "renamed"),
    (re.compile(r"\brefactored\b", re.I), "refactored"),
    (re.compile(r"\bnow (?:we|it|this|returns|uses|handles|does)\b", re.I), "now we/it ..."),
    (re.compile(
        r"\b(?:added|changed|removed|moved|updated|introduced|replaced|deleted)\s+"
        r"(?:to|for|from|by|with|because|so|this|that|these|those|it|its|the|a|an|"
        r"support|handling|logic|method|field|property|parameter|param|call|check|line|"
        r"code|block|class|file|test|comment|import|usage|reference)\b", re.I),
     "change narration (added/changed/removed ...)"),
]

# Rule 8: issue and PR references.
RULE_8 = [
    (re.compile(r"\b(?:issue|pr|pull request|work[- ]?item)\s*#?\s*\d+", re.I), "issue/PR number"),
    (re.compile(r"github\.com/[^/\s]+/[^/\s]+/(?:issues|pull)/\d+", re.I), "GitHub issue/PR URL"),
]

# Rule 8, bare "#12". Not checked in CSS, where "#333" is a colour.
RULE_8_HASH = (re.compile(r"(?<![\w&])#\d+\b"), "issue/PR reference (#N)")

# Rule 8: product code never mentions Claude or its tooling.
RULE_8_TOOLING = [
    (re.compile(r"\bclaude\b", re.I), "reference to Claude"),
    (re.compile(r"\.claude/", re.I), "reference to the .claude folder"),
]

# Writing style: formal words with a plain replacement. Only unambiguous swaps, because
# a false block costs more than it saves.
WRITING_STYLE = [
    (re.compile(r"\butili[sz](?:e|es|ed|ing)\b", re.I), "utilise", "use"),
    (re.compile(r"\bleverag(?:e|es|ed|ing)\b", re.I), "leverage", "use"),
    (re.compile(r"\bsubsequently\b", re.I), "subsequently", "then"),
    (re.compile(r"\bthereafter\b", re.I), "thereafter", "after"),
    (re.compile(r"\bfacilitat(?:e|es|ed|ing)\b", re.I), "facilitate", "help / let / make"),
    (re.compile(r"\bregarding\b", re.I), "regarding", "about"),
    (re.compile(r"\binitiat(?:e|es|ed|ing)\b", re.I), "initiate", "start"),
    (re.compile(r"\bin order to\b", re.I), "in order to", "to"),
    (re.compile(r"\bsufficient\b", re.I), "sufficient", "enough"),
    (re.compile(r"\bthe majority of\b", re.I), "the majority of", "most"),
    (re.compile(r"\bmirrors\b", re.I), "mirrors", "same as / matches"),
    (re.compile(r"\baggregates\b", re.I), "aggregates", "groups"),
    (re.compile(r"\bnormali[sz]es\b", re.I), "normalises", "handles / treats"),
]

# Rule 6: commented-out code. Narrow on purpose: the comment must look like a statement.
CODE_KEYWORD = re.compile(
    r"^(?:var|const|public|private|protected|internal|static|void|async|await|"
    r"return|using|namespace|class|interface|foreach|switch)\b"
)


def looks_like_code(text: str) -> bool:
    stripped = text.strip()
    if not stripped:
        return False
    if (stripped.endswith(";") or stripped in ("{", "}", "});", "},")) and re.search(r"[=(){}<>]", stripped):
        return True
    return bool(CODE_KEYWORD.match(stripped)) and bool(re.search(r"[=(;{]", stripped))


def comment_fragments(line: str) -> list[str]:
    """Returns the comment text on a source line.

    Handles full-line `//`, `///`, `/*`, `*`, `@*` and inline ` //`. Skips the `//` in
    `https://`, because it follows ':' and not whitespace.
    """
    stripped = line.lstrip()
    match = re.match(r"(?://+|/\*+|@\*|\*+)\s?(.*?)(?:\*/|\*@)?\s*$", stripped)
    if match:
        return [match.group(1)]
    match = re.search(r"(?:^|\s)//+\s?(.*)$", line)
    if match:
        return [match.group(1)]
    match = re.search(r"/\*\s?(.*?)\s*\*/", line)
    if match:
        return [match.group(1)]
    match = re.search(r"@\*\s?(.*?)\s*\*@", line)
    if match:
        return [match.group(1)]
    return []


def check_content(content: str, file_path: str) -> list[tuple[int, str, str, str]]:
    is_css = file_path.endswith(".css")
    violations = []
    for line_number, line in enumerate(content.split("\n"), 1):
        for fragment in comment_fragments(line):
            if not fragment.strip():
                continue

            rule_8 = RULE_8 if is_css else RULE_8 + [RULE_8_HASH]
            for pattern, label in rule_8:
                if pattern.search(fragment):
                    violations.append((line_number, "Rule 8 (no issue/PR references)", label, line.strip()))
                    break
            for pattern, label in RULE_8_TOOLING:
                if pattern.search(fragment):
                    violations.append((line_number, "Rule 8 (no Claude/tooling references)", label, line.strip()))
                    break
            for pattern, label in RULE_7:
                if pattern.search(fragment):
                    violations.append((line_number, "Rule 7 (describe the current state, not changes)", label, line.strip()))
                    break
            for pattern, formal, plain in WRITING_STYLE:
                if pattern.search(fragment):
                    violations.append((line_number, "writing-style.md (word swaps)", f"{formal} -> {plain}", line.strip()))
                    break
            if not is_css and looks_like_code(fragment):
                violations.append((line_number, "Rule 6 (no commented-out code)", "looks like commented-out code", line.strip()))
    return violations


def new_text(tool_input: dict) -> str:
    parts = [tool_input.get("content") or "", tool_input.get("new_string") or ""]
    for edit in tool_input.get("edits") or []:
        parts.append(edit.get("new_string") or "")
    return "\n".join(part for part in parts if part)


def main() -> None:
    try:
        data = json.load(sys.stdin)
    except Exception:
        sys.exit(0)

    if data.get("tool_name") not in ("Write", "Edit", "MultiEdit"):
        sys.exit(0)

    tool_input = data.get("tool_input") or {}
    file_path = (tool_input.get("file_path") or "").lower()
    if not file_path.endswith(SOURCE_EXTENSIONS):
        sys.exit(0)

    violations = check_content(new_text(tool_input), file_path)
    if not violations:
        sys.exit(0)

    print("🔴 GUARDRAIL VIOLATION: comment rules (standards.md rules 6-8 / writing-style.md)")
    print(f"File: {tool_input.get('file_path')}")
    print("")
    for line_number, rule, label, text in violations:
        print(f"  Line {line_number} - {rule}: {label}")
        print(f"    {text[:120]}")
    print("")
    print("Fix the comments, not the behaviour of the code:")
    print("  - Say what the code does now, not what changed.")
    print("  - No issue/PR references and no Claude references in source.")
    print("  - Delete commented-out code; git keeps the history.")
    print("  - Swap the formal word for the plain one.")
    print("If a flagged line is a false positive, reword it. Never route the write through the shell.")
    sys.exit(2)


if __name__ == "__main__":
    main()
