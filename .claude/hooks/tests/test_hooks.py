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

    def test_prefixed_variable_name_is_blocked(self):
        self.assertBlocks(write("src/Foo.cs", 'var dbPass' + 'word = "' + "Sup3rS3cret!" + '";'))

    def test_prefixed_json_name_is_blocked(self):
        self.assertBlocks(write("appsettings.json", '"HelloApi' + 'Key": "' + "a1b2c3d4e5f6g7h8" + '"'))

    def test_unquoted_yaml_value_is_blocked(self):
        self.assertBlocks(write("compose.yml", "  DB_PASS" + "WORD: " + "Sup3rS3cret99"))

    def test_csproj_attribute_is_blocked(self):
        self.assertBlocks(write("src/Foo.csproj", '<Item Api' + 'Key="' + "a1b2c3d4e5f6g7h8" + '" />'))

    def test_csproj_element_is_blocked(self):
        self.assertBlocks(write("src/Foo.csproj", "<ApiPass" + "word>" + "Sup3rS3cret!" + "</ApiPassword>"))

    def test_private_key_in_file_without_extension_is_blocked(self):
        self.assertBlocks(write("deploy/id_ed25519", "-----BEGIN OPENSSH " + "PRIVATE KEY-----"))

    def test_key_hash_in_the_shapes_of_this_repo_is_blocked(self):
        digest = "ab" * 32
        for file_path, content in (
            ("tests/Foo.cs", 'builder.UseSetting("ApiKeys:0:Sha' + f'256", "{digest}");'),
            ("tests/Foo.cs", '["ApiKeys:0:Sha' + f'256"] = "{digest}",'),
            ("deploy/x.service", "Environment=ApiKeys__0__Sha" + f"256={digest}"),
            ("deploy/app.env", "ApiKeys__0__Sha" + f"256={digest} # laptop"),
        ):
            with self.subTest(content=content):
                self.assertBlocks(write(file_path, content))

    def test_api_key_in_a_header_is_blocked(self):
        key = "a1b2c3d4" * 4
        for file_path, content in (
            ("README.md", "X-Api-" + f"Key: {key}"),
            ("deploy/check.sh", 'curl -H "X-Api-' + f'Key: {key}" https://example.test'),
            ("src/Foo.cs", 'request.Headers.Add("X-Api-' + f'Key", "{key}");'),
            ("src/Foo.cs", 'headers["X-Api-' + f'Key"] = "{key}";'),
        ):
            with self.subTest(content=content):
                self.assertBlocks(write(file_path, content))

    def test_header_with_a_placeholder_or_variable_is_allowed(self):
        for file_path, content in (
            ("README.md", "Send the key in the X-Api-Key: <api-key> header."),
            ("deploy/check.sh", 'curl -H "X-Api-Key: $KEY" https://example.test'),
            ("src/Foo.cs", "request.Headers.Add(ApiKeyDefaults.HeaderName, key);"),
            ("src/Foo.cs", 'request.Headers.Add("X-Api-Key", generatedApiKeyValue);'),
        ):
            with self.subTest(content=content):
                self.assertAllows(write(file_path, content))

    def test_workflow_permission_is_allowed(self):
        self.assertAllows(write(".github/workflows/ci.yml", "      id-token: write"))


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

    def test_gh_pr_merge_with_admin_is_blocked(self):
        self.assertBlocks(shell("gh pr merge 3 --merge --admin"))

    def test_gh_pr_merge_with_repo_option_and_admin_is_blocked(self):
        self.assertBlocks(shell("gh pr -R someone/repo merge 3 --admin"))

    def test_gh_pr_comment_after_repo_option_is_blocked(self):
        self.assertBlocks(shell("gh pr -R someone/repo comment 3 --body x"))

    def test_gh_api_write_is_blocked(self):
        self.assertBlocks(shell("gh api -X POST repos/x/y/issues -f title=t"))

    def test_gh_api_attached_method_is_blocked(self):
        self.assertBlocks(shell("gh api -XPOST repos/x/y/issues"))

    def test_gh_api_field_with_equals_is_blocked(self):
        self.assertBlocks(shell("gh api repos/x/y/issues --field=title=t"))

    def test_gh_variable_set_is_blocked(self):
        self.assertBlocks(shell("gh variable set DEPLOY_ENABLED --body true"))

    def test_push_inside_if_is_blocked(self):
        self.assertBlocks(shell("if true; then git push --force origin x; fi"))

    def test_push_inside_loop_is_blocked(self):
        self.assertBlocks(shell("for b in a; do git push origin main; done"))

    def test_push_inside_brackets_is_blocked(self):
        self.assertBlocks(shell("(git push origin main)"))

    def test_push_inside_powershell_block_is_blocked(self):
        self.assertBlocks(shell("if ($true) {git push -f}", "PowerShell"))

    def test_ssh_behind_timeout_is_blocked(self):
        self.assertBlocks(shell("timeout 60 ssh deploy@example.test"))

    def test_ssh_behind_sudo_option_is_blocked(self):
        self.assertBlocks(shell("sudo -n ssh deploy@example.test"))

    def test_push_of_at_sign_on_main_is_blocked(self):
        self._assert_blocked_on_main("git push origin @")

    def test_push_with_redirection_on_main_is_blocked(self):
        self._assert_blocked_on_main("git push 2>&1")

    def test_push_with_line_continuation_is_blocked(self):
        self.assertBlocks(shell("git push origin x \\\n  --force"))

    def test_second_branch_in_delete_is_checked(self):
        with tempfile.TemporaryDirectory() as repo:
            self._init_repo(repo)
            subprocess.run(["git", "switch", "-q", "-c", "local-only"], cwd=repo, check=True)
            subprocess.run(["git", "commit", "-q", "--allow-empty", "-m", "Local work"], cwd=repo, check=True)
            subprocess.run(["git", "switch", "-q", "main"], cwd=repo, check=True)
            subprocess.run(["git", "branch", "-q", "merged"], cwd=repo, check=True)
            subprocess.run(["git", "update-ref", "refs/remotes/origin/main", "main"], cwd=repo, check=True)
            self.assertAllows(shell("git branch -D merged", cwd=repo), cwd=repo)
            self.assertBlocks(shell("git branch -D merged local-only", cwd=repo), cwd=repo)

    def test_hooks_path_option_is_blocked(self):
        self.assertBlocks(shell('git -c core.hooksPath=/dev/null commit -m "x"'))

    def test_delete_of_repo_root_from_subfolder_is_blocked(self):
        with tempfile.TemporaryDirectory() as repo:
            self._init_repo(repo)
            subfolder = os.path.join(repo, "src", "app")
            os.makedirs(subfolder)
            self.assertBlocks(shell("rm -rf ../../../" + os.path.basename(repo), cwd=subfolder), cwd=repo)
            self.assertBlocks(shell(f'rm -rf "{repo.replace(os.sep, "/")}"', cwd=subfolder), cwd=repo)
            self.assertAllows(shell("rm -rf bin", cwd=subfolder), cwd=repo)

    def test_command_after_an_apostrophe_is_blocked(self):
        self.assertBlocks(shell("# don't\ngit push --force origin x"))
        self.assertBlocks(shell("cat <<'EOF'\nit's fine\nEOF\ngit push --force origin x"))

    def test_heredoc_read_by_a_shell_is_checked(self):
        self.assertBlocks(shell("bash <<'EOF'\nssh deploy@example.test\nEOF"))

    def test_message_line_that_starts_with_ssh_is_allowed(self):
        self.assertAllows(shell("git commit -F - <<'EOF'\nTitle\n\nssh is no longer needed\nEOF"))
        self.assertAllows(shell('git commit -m "$(cat <<\'EOF\'\nTitle\n\nssh is off\nEOF\n)"'))
        self.assertAllows(shell("git commit -m @'\nTitle\nssh is off\n'@", "PowerShell"))

    def test_command_inside_another_is_blocked(self):
        for command in (
            'out="$(ssh deploy@example.test uptime)"',
            'out="$(git push origin main)"',
            'echo "`ssh deploy@example.test uptime`"',
            "bash -c 'git push --force origin x'",
            "eval 'ssh deploy@example.test'",
            "cat <<EOF\n$(git push -f)\nEOF",
            "cat <<EOF\nit's `ssh deploy@example.test uptime`\nEOF",
            "git commit -F - <<EOF\nTitle $(ssh deploy@example.test uptime)\nEOF",
        ):
            with self.subTest(command=command):
                self.assertBlocks(shell(command))
        for command in (
            "$r = git push origin main 2>&1",
            "$r=git push -f",
            "$x = ssh deploy@example.test uptime",
            'Write-Output "$(ssh deploy@example.test uptime)"',
            "cmd /c ssh deploy@example.test",
            'powershell -NoProfile -Command "git push -f"',
            "iex 'ssh deploy@example.test'",
            "[string]$r = git push origin main",
            "[string] $r = git push origin main",
            "powershell git push -f",
            "powershell -ExecutionPolicy Bypass git push -f",
            '<# note #> Write-Output "$(ssh deploy@example.test)"',
            'powershell "git push -f"',
            'pwsh -Com "git push -f"',
            '$m = @"\n$(ssh deploy@example.test)\n"@',
        ):
            with self.subTest(command=command):
                self.assertBlocks(shell(command, "PowerShell"))

    def test_command_inside_another_runs_in_the_folder_of_the_line(self):
        with tempfile.TemporaryDirectory() as on_main, tempfile.TemporaryDirectory() as on_feature:
            self._init_repo(on_main)
            self._init_repo(on_feature)
            subprocess.run(["git", "switch", "-q", "-c", "feature/x"], cwd=on_feature, check=True)
            to_feature = f'cd "{on_feature.replace(os.sep, "/")}" && echo "$(git push)"'
            to_main = f'cd "{on_main.replace(os.sep, "/")}" && echo "$(git push)"'
            self.assertAllows(shell(to_feature, cwd=on_main), cwd=on_main)
            self.assertBlocks(shell(to_main, cwd=on_feature), cwd=on_feature)
            # Also when a command in another folder holds a `$(...)` too.
            main, feature = (f'"{folder.replace(os.sep, "/")}"' for folder in (on_main, on_feature))
            for sha in ('sha="$(git rev-parse HEAD)"', "sha=$(git rev-parse HEAD)", "n=$((n+1))",
                        'sha="$(git rev-parse HEAD)"; a=(x y)'):
                with self.subTest(sha=sha):
                    self.assertAllows(shell(f'{sha}; cd {feature} && out="$(git push)"', cwd=on_main), cwd=on_main)
                    in_text = f"{sha}; cd {main}; cat <<EOF\n$(git push)\nEOF"
                    self.assertBlocks(shell(in_text, cwd=on_feature), cwd=on_feature)

    def test_a_cd_in_a_subshell_ends_with_it(self):
        with tempfile.TemporaryDirectory() as on_main, tempfile.TemporaryDirectory() as on_feature:
            self._init_repo(on_main)
            self._init_repo(on_feature)
            subprocess.run(["git", "switch", "-q", "-c", "feature/x"], cwd=on_feature, check=True)
            main, feature = (f'"{folder.replace(os.sep, "/")}"' for folder in (on_main, on_feature))
            for command in (
                f"( cd {main} && git status ) && git push",
                f"(cd {main}; (cd {main}; ls)); git push",
                f"x=$(cd {main} && git rev-parse HEAD); git push",
                f"(cd {main} && git status); out=$(git push 2>&1)",
            ):
                with self.subTest(command=command):
                    self.assertAllows(shell(command, cwd=on_feature), cwd=on_feature)
            for command in (
                f'(cd {main} && out="$(git push 2>&1)"; echo "$out")',
                f"(cd {main} && echo `git push`)",
                f"(cd {main} && out=$(git push))",
                f'(cd {main} && out=$(echo "$(git push)"))',
                f'echo "==="; (cd {main} && out="$(git push)")',
                f'x="$(date)"; (true); cd {main}; cat <<< "$(git push)"',
                f"(cd {feature}; ls); cd {main}; out=\"$(git push)\"",
                f'(cd {main}; case "$x" in a) echo hi;; esac; git push)',
                f'(cd {main}; grep -c ")" f; git push)',
            ):
                with self.subTest(command=command):
                    self.assertBlocks(shell(command, cwd=on_feature), cwd=on_feature)
            self.assertAllows(shell(f'( cd {feature} && out="$(git push)" )', cwd=on_main), cwd=on_main)
            self.assertBlocks(shell(f"(cd {feature} && git status); git push", cwd=on_main), cwd=on_main)
            self.assertBlocks(shell(f"(cd {main} && git push)", cwd=on_feature), cwd=on_feature)
            self.assertBlocks(shell(f"cd {main}; (cd {feature}; ls); git push", cwd=on_feature), cwd=on_feature)
            # PowerShell brackets start no subshell, so the `cd` stays.
            self.assertBlocks(shell(f"(cd {main}); git push", "PowerShell", cwd=on_feature), cwd=on_feature)

    def test_unreadable_inner_command_keeps_the_outer_block(self):
        self.assertBlocks(shell("ssh deploy@example.test; bash -c 'echo \\'"))

    def test_text_that_runs_nothing_is_allowed(self):
        for command in (
            "git commit -m 'Explain $(ssh) and `ssh`'",
            'echo "\\$(ssh deploy@example.test)"',
            'bash -c "dotnet test"',
            'sha="$(git rev-parse HEAD)"',
            "# check the `ssh` config",
            "ls # see `gh release create` in docs",
            "cat <<EOF\n\\$(ssh deploy@example.test)\nEOF",
            "cat <<'EOF'\n$(ssh deploy@example.test)\nEOF",
        ):
            with self.subTest(command=command):
                self.assertAllows(shell(command))
        for command in (
            "$sha = git rev-parse HEAD",
            "$tool = 'ssh'",
            "$tool='C:/Windows/System32/OpenSSH/ssh.exe'",
            'pwsh -File ./build.ps1 -Note "ssh is off"',
            'powershell -NoProfile -File ./build.ps1 -Note "ssh is off"',
        ):
            with self.subTest(command=command):
                self.assertAllows(shell(command, "PowerShell"))

    def test_github_delete_and_rerun_are_blocked(self):
        for command in ("gh issue delete 3 --yes", "gh run delete 5", "gh run rerun 5", "gh run cancel 5"):
            with self.subTest(command=command):
                self.assertBlocks(shell(command))

    def test_published_pr_merge_and_github_reads_are_allowed(self):
        for command in (
            "gh pr merge 3 --merge --match-head-commit abc1234",
            "gh variable list",
            "gh secret list",
            "gh ruleset view 1",
            "command -v ssh",
            "git push -u origin feature/x 2>&1",
        ):
            with self.subTest(command=command):
                self.assertAllows(shell(command))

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

    def _assert_blocked_on_main(self, command: str) -> None:
        with tempfile.TemporaryDirectory() as repo:
            self._init_repo(repo)
            self.assertBlocks(shell(command, cwd=repo), cwd=repo)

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
