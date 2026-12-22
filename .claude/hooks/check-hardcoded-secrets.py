#!/usr/bin/env python3
"""
Hook: check-hardcoded-secrets
Triggered: PreToolUse (before Write or Edit)

Blocks a write that puts a secret into a file: passwords, API keys, tokens, private
keys, key hashes, cloud access keys and connection strings with a password. See
CLAUDE.md, Hard rules.

Test files are scanned too: tests generate their keys at runtime, so a key literal
in a test is a mistake as well. Comment lines are scanned too: a secret in a
comment is still a leaked secret.

Exit 0 = pass
Exit 2 = block (Claude sees the message on stderr and fixes the write)
"""

import json
import re
import sys

# Force UTF-8 on the hook's streams. On Windows the child process defaults to cp1252,
# which raises UnicodeEncodeError on the marker below. A crash exits non-2, and for a
# PreToolUse hook that is NON-blocking, so the write would go through (fail open).
# PreToolUse feeds STDERR (not stdout) back to Claude on exit 2, so print to stderr.
try:
    sys.stdout.reconfigure(encoding="utf-8")
    sys.stderr.reconfigure(encoding="utf-8")
except Exception:
    pass
sys.stdout = sys.stderr

SCANNED_EXTENSIONS = (
    ".cs", ".razor", ".json", ".yml", ".yaml", ".sh", ".bash", ".conf", ".service",
    ".ps1", ".psm1", ".py", ".env", ".config", ".xml", ".props", ".targets", ".md",
    ".example", ".txt", ".ini", ".csproj",
)

SECRET_NAME = (
    r"(?:api[_-]?keys?|secret|client[_-]?secret|password|passwd|pwd|token|"
    r"access[_-]?key|private[_-]?key|sha256)"
)

# Files where NAME=value without quotes is a config line, not code.
ENV_STYLE_EXTENSIONS = (
    ".env", ".service", ".sh", ".bash", ".conf", ".example", ".ini", ".txt", ".md", ".yml", ".yaml",
)

ENV_ASSIGNMENT = re.compile(
    r"(?i)^\s*(?:export\s+)?[A-Z0-9_]*" + SECRET_NAME + r"[A-Z0-9_]*\s*=\s*([^\s\"'#]{12,})\s*(?:#.*)?$"
)

PRIVATE_KEY_PATTERN = (re.compile(r"-----BEGIN [A-Z ]*PRIVATE KEY-----"), "private key block")

YAML_EXTENSIONS = (".yml", ".yaml")
YAML_ASSIGNMENT = re.compile(
    r"(?i)^\s*(?:-\s*)?[\w.-]*" + SECRET_NAME + r"\s*:\s*([^\s\"'#{\[|>&*]{8,})\s*(?:#.*)?$"
)

XML_EXTENSIONS = (".xml", ".config", ".props", ".targets", ".csproj")
XML_ELEMENT = re.compile(r"(?i)<[\w.-]*" + SECRET_NAME + r">\s*([^<\s]{8,})\s*</")

SECRET_PATTERNS = [
    # C#, JSON, YAML: name = "value" or "name": "value", also with a prefix such as dbPassword.
    (re.compile(r"(?i)\b[\w-]*?" + SECRET_NAME + r"\b[\"']?\s*[:=]\s*[\"']([^\"'\s]{8,})[\"']"),
     "secret assigned to a named value"),
    PRIVATE_KEY_PATTERN,
    # A key hash in any shape, such as UseSetting("...:Sha256", "...") or a systemd Environment= line.
    (re.compile(r"(?i)sha256\b.*?\b([0-9a-f]{64})\b"), "API key hash"),
    # The header with its value, as text or as a name and value in code.
    (re.compile(r"(?i)X-Api-Key:\s*([A-Za-z0-9+/_=-]{16,})"), "API key in a header"),
    (re.compile(r"(?i)X-Api-Key[\"']\s*[\]=,:\s]+\s*[\"']([^\"'\s]{16,})[\"']"), "API key in a header"),
    (re.compile(r"\bgh[pousr]_[A-Za-z0-9]{36,}\b"), "GitHub token"),
    (re.compile(r"\bgithub_pat_[A-Za-z0-9_]{22,}\b"), "GitHub fine-grained token"),
    (re.compile(r"\bAKIA[0-9A-Z]{16}\b"), "AWS access key"),
    (re.compile(r"\beyJ[A-Za-z0-9_-]{10,}\.eyJ[A-Za-z0-9_-]{10,}\.[A-Za-z0-9_-]{10,}"), "JSON web token"),
    (re.compile(r"(?i)\b(?:password|pwd)\s*=\s*([^;\"'\s]{4,})\s*;"), "connection string with a password"),
]

# A value that is clearly a placeholder or a reference to where the secret really lives.
PLACEHOLDER = re.compile(
    r"^(?:<.*>|\$.*|\{.*\}|%.*%|\*+|x+|\.{3}|changeme|placeholder|example.*|your.*|"
    r"test[-_]?value|redacted|none|null|empty)$",
    re.IGNORECASE,
)


def is_placeholder(match: re.Match) -> bool:
    if not match.groups():
        return False
    value = match.group(1) or ""
    return bool(PLACEHOLDER.match(value)) or "secrets." in value or "vars." in value


def new_text(tool_input: dict) -> str:
    parts = [tool_input.get("content") or "", tool_input.get("new_string") or ""]
    for edit in tool_input.get("edits") or []:
        parts.append(edit.get("new_string") or "")
    return "\n".join(part for part in parts if part)


def find_violations(content: str, file_path: str) -> list[str]:
    # A private key often sits in a file without an extension, such as id_ed25519.
    patterns = list(SECRET_PATTERNS) if file_path.endswith(SCANNED_EXTENSIONS) else [PRIVATE_KEY_PATTERN]
    if file_path.endswith(ENV_STYLE_EXTENSIONS):
        patterns.append((ENV_ASSIGNMENT, "secret in an environment assignment"))
    if file_path.endswith(YAML_EXTENSIONS):
        patterns.append((YAML_ASSIGNMENT, "secret in a YAML value"))
    if file_path.endswith(XML_EXTENSIONS):
        patterns.append((XML_ELEMENT, "secret in an XML element"))

    violations = []
    for line_number, line in enumerate(content.split("\n"), 1):
        for pattern, label in patterns:
            match = pattern.search(line)
            if match and not is_placeholder(match):
                violations.append(f"  Line {line_number} ({label}): {line.strip()[:120]}")
                break
    return violations


def main() -> None:
    try:
        data = json.load(sys.stdin)
    except Exception:
        sys.exit(0)

    if data.get("tool_name") not in ("Write", "Edit", "MultiEdit"):
        sys.exit(0)

    tool_input = data.get("tool_input") or {}
    file_path = (tool_input.get("file_path") or "").lower()
    violations = find_violations(new_text(tool_input), file_path)
    if not violations:
        sys.exit(0)

    print("🔴 GUARDRAIL VIOLATION: hardcoded secret (CLAUDE.md, Hard rules)")
    print(f"File: {tool_input.get('file_path')}")
    print("")
    for violation in violations:
        print(violation)
    print("")
    print("Fix: never put secrets, keys, tokens or key hashes in the repo.")
    print("Production secrets live in /etc/roelstevens-dev/app.env on the VPS and in the")
    print("GitHub 'production' environment. Tests generate keys at runtime.")
    print("Use a placeholder such as <api-key-sha256> in docs and examples.")
    print("Never route the write through the shell to get around this hook.")
    sys.exit(2)


if __name__ == "__main__":
    main()
