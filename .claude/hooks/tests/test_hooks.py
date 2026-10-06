#!/usr/bin/env python3
"""Tests for the Claude Code hooks in .claude/hooks.

Each hook gets at least one input it must block (exit 2) and one it must allow (exit 0),
so a broken hook cannot quietly let everything through. Run with:

    python .claude/hooks/tests/test_hooks.py

Secret-like samples are built at runtime, so this file does not trip the secret hook.
"""

import json
import os
import subprocess
import sys
import tempfile
import unittest

HOOKS_DIR = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

BLOCK = 2
ALLOW = 0


def run_hook(hook: str, payload: dict, cwd: str | None = None) -> subprocess.CompletedProcess:
    env = dict(os.environ)
    if cwd:
        env["CLAUDE_PROJECT_DIR"] = cwd
    return subprocess.run(
        [sys.executable, os.path.join(HOOKS_DIR, hook)],
        input=json.dumps(payload),
        capture_output=True,
        text=True,
        encoding="utf-8",
        cwd=cwd,
        env=env,
        timeout=30,
    )


def write(file_path: str, content: str) -> dict:
    return {"tool_name": "Write", "tool_input": {"file_path": file_path, "content": content}}


def edit(file_path: str, new_string: str) -> dict:
    return {"tool_name": "Edit", "tool_input": {"file_path": file_path, "old_string": "x", "new_string": new_string}}


def shell(command: str, tool_name: str = "Bash", cwd: str | None = None) -> dict:
    payload = {"tool_name": tool_name, "tool_input": {"command": command}}
    if cwd:
        payload["cwd"] = cwd
    return payload


class HookTestCase(unittest.TestCase):
    hook = ""

    def assertBlocks(self, payload: dict, cwd: str | None = None) -> None:
        result = run_hook(self.hook, payload, cwd)
        self.assertEqual(BLOCK, result.returncode, f"expected a block for {payload}\n{result.stderr}")
        self.assertIn("🔴", result.stderr)

    def assertAllows(self, payload: dict, cwd: str | None = None) -> None:
        result = run_hook(self.hook, payload, cwd)
        self.assertEqual(ALLOW, result.returncode, f"expected no block for {payload}\n{result.stderr}")


class HardcodedSecretsTests(HookTestCase):
    hook = "check-hardcoded-secrets.py"

    def test_password_assignment_in_csharp_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", 'var pass' + 'word = "' + "Sup3rS3cret!" + '";'))

    def test_api_key_in_json_is_blocked(self):
        self.assertBlocks(write("appsettings.json", '{ "Api' + 'Key": "' + "a1b2c3d4e5f6g7h8" + '" }'))

    def test_key_hash_in_env_file_is_blocked(self):
        self.assertBlocks(write("deploy/app.env", "ApiKeys__0__Sha" + "256=" + "ab" * 32))

    def test_private_key_is_blocked(self):
        self.assertBlocks(write("deploy/notes.md", "-----BEGIN OPENSSH " + "PRIVATE KEY-----"))

    def test_github_token_in_test_file_is_blocked(self):
        self.assertBlocks(edit("tests/Foo.Tests/FooTests.cs", 'const string t = "' + "gh" + "p_" + "A" * 36 + '";'))

    def test_connection_string_with_password_is_blocked(self):
        self.assertBlocks(write("src/appsettings.json", '"Db": "Server=x;User Id=y;Pass' + 'word=hunter22;"'))

    def test_placeholder_is_allowed(self):
        self.assertAllows(write("deploy/app.env.example", "ApiKeys__0__Sha256=<api-key-sha256>"))

    def test_github_secret_reference_is_allowed(self):
        self.assertAllows(write(".github/workflows/ci.yml", "  key: ${{ secrets.DEPLOY_SSH_KEY }}"))

    def test_header_name_constant_is_allowed(self):
        self.assertAllows(write("src/ApiKeyDefaults.cs", 'public const string HeaderName = "X-Api-Key";'))

    def test_csharp_hash_assignment_is_allowed(self):
        self.assertAllows(write("src/Hashing.cs", "    sha256 = Convert.ToHexString(hashBytes);"))

    def test_unscanned_extension_is_allowed(self):
        self.assertAllows(write("image.svg", 'pass' + 'word = "' + "Sup3rS3cret!" + '"'))


class PiiInLogsTests(HookTestCase):
    hook = "check-pii-in-logs.py"

    def test_email_in_log_call_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", 'logger.LogInformation("Sent mail to {Email}", user.Email);'))

    def test_ip_address_in_log_call_is_blocked(self):
        self.assertBlocks(edit("src/Foo.cs", 'logger.LogWarning("Rejected {Ip}", context.Connection.RemoteIpAddress);'))

    def test_whole_request_in_log_call_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", 'logger.LogDebug("Got {@Request}", request);'))

    def test_entity_id_in_log_call_is_allowed(self):
        self.assertAllows(write("src/Foo.cs", 'logger.LogInformation("Key {KeyName} used for {Project}", key.Name, slug);'))

    def test_comment_is_allowed(self):
        self.assertAllows(write("src/Foo.cs", "// Never log the email address here."))


class CommentRulesTests(HookTestCase):
    hook = "check-comment-rules.py"

    def test_change_narration_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", "// Changed from 60 to 120 seconds"))

    def test_added_support_narration_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", "// Added support for Dutch greetings"))

    def test_commented_out_code_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", "// var x = Compute(y);"))

    def test_issue_reference_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", "// Workaround for #42"))

    def test_claude_reference_is_blocked(self):
        self.assertBlocks(write("src/Foo.razor", "@* Generated by Claude *@"))

    def test_formal_word_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", "/// <summary>Utilises the cache.</summary>"))

    def test_plain_comment_is_allowed(self):
        self.assertAllows(write("src/Foo.cs", "// Falls back to English when the language is unknown."))

    def test_url_in_code_is_allowed(self):
        self.assertAllows(write("src/Foo.cs", 'var url = "https://github.com/RMWMStevens/roelstevens.dev";'))

    def test_css_colour_is_allowed(self):
        self.assertAllows(write("wwwroot/app.css", "/* #333 text on #fafafa background */"))


class DangerousCommandsTests(HookTestCase):
    hook = "check-dangerous-commands.py"

    def test_force_push_is_blocked(self):
        self.assertBlocks(shell("git push --force origin feature/x"))

    def test_force_push_short_flag_is_blocked(self):
        self.assertBlocks(shell("git push -uf origin feature/x"))

    def test_push_to_main_is_blocked(self):
        self.assertBlocks(shell("git push origin main"))

    def test_push_to_main_via_refspec_is_blocked(self):
        self.assertBlocks(shell("git push origin HEAD:refs/heads/main"))

    def test_push_after_cd_is_blocked(self):
        self.assertBlocks(shell("cd /tmp && git push origin +feature/x"))

    def test_no_verify_commit_is_blocked(self):
        self.assertBlocks(shell('git commit --no-verify -m "Add page"'))

    def test_commit_n_is_blocked(self):
        self.assertBlocks(shell('git commit -n -m "Add page"'))

    def test_reset_hard_is_blocked(self):
        self.assertBlocks(shell("git reset --hard HEAD~1"))

    def test_clean_force_is_blocked(self):
        self.assertBlocks(shell("git clean -xdf"))

    def test_discard_working_tree_is_blocked(self):
        self.assertBlocks(shell("git checkout -- ."))

    def test_hooks_path_change_is_blocked(self):
        self.assertBlocks(shell("git config core.hooksPath /dev/null"))

    def test_ssh_is_blocked(self):
        self.assertBlocks(shell("ssh deploy@example.test uptime"))

    def test_scp_in_powershell_is_blocked(self):
        self.assertBlocks(shell(r'& "C:\Windows\System32\OpenSSH\scp.exe" out.tar.gz deploy@example.test:', "PowerShell"))

    def test_powershell_remoting_is_blocked(self):
        self.assertBlocks(shell("Enter-PSSession -HostName example.test", "PowerShell"))

    def test_gh_pr_merge_is_blocked(self):
        self.assertBlocks(shell("gh pr merge 3 --squash"))

    def test_gh_api_write_is_blocked(self):
        self.assertBlocks(shell("gh api -X POST repos/x/y/issues -f title=t"))

    def test_nuget_push_is_blocked(self):
        self.assertBlocks(shell("dotnet nuget push pkg.nupkg"))

    def test_recursive_delete_of_parent_is_blocked(self):
        self.assertBlocks(shell("rm -rf .."))

    def test_recursive_delete_of_drive_root_is_blocked(self):
        self.assertBlocks(shell(r"Remove-Item -Recurse -Force C:\ ", "PowerShell"))

    def test_hidden_after_separator_is_blocked(self):
        self.assertBlocks(shell("dotnet build && git push -f"))

    def test_unpushed_branch_delete_is_blocked(self):
        with tempfile.TemporaryDirectory() as repo:
            self._init_repo(repo)
            subprocess.run(["git", "switch", "-q", "-c", "local-only"], cwd=repo, check=True)
            subprocess.run(["git", "commit", "-q", "--allow-empty", "-m", "Local work"], cwd=repo, check=True)
            subprocess.run(["git", "switch", "-q", "main"], cwd=repo, check=True)
            result = run_hook(self.hook, shell("git branch -D local-only", cwd=repo), cwd=repo)
            self.assertEqual(BLOCK, result.returncode, result.stderr)
            self.assertTrue(os.path.isfile(os.path.join(repo, ".claude", "logs", "branch-removals.log")))

    def test_normal_workflow_is_allowed(self):
        for command in (
            "dotnet build -c Release",
            "dotnet test",
            "git status",
            "git diff --stat",
            "git switch -c feature/new-project",
            'git commit -m "Add project page; list endpoints"',
            "git push -u origin feature/x",
            "git restore --staged .",
            "rm -rf out",
            "ssh-keygen -t ed25519 -f key -N ''",
            "gh pr view 3",
            "curl -fsS http://localhost:5080/health",
        ):
            with self.subTest(command=command):
                self.assertAllows(shell(command))

    def test_powershell_workflow_is_allowed(self):
        for command in (
            "dotnet build; if ($?) { dotnet test }",
            r"Remove-Item -Recurse -Force .\out",
            'git commit -m "Fix 404 page"',
        ):
            with self.subTest(command=command):
                self.assertAllows(shell(command, "PowerShell"))

    def test_unparsable_command_is_allowed(self):
        self.assertAllows(shell('echo "unbalanced'))

    @staticmethod
    def _init_repo(repo: str) -> None:
        def run(*args: str) -> None:
            subprocess.run(["git", *args], cwd=repo, check=True, capture_output=True)

        run("init", "-q", "-b", "main")
        run("config", "user.email", "test@example.test")
        run("config", "user.name", "Test")
        run("config", "commit.gpgsign", "false")
        run("commit", "-q", "--allow-empty", "-m", "Initial")


if __name__ == "__main__":
    unittest.main(verbosity=2)
