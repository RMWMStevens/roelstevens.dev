#!/usr/bin/env python3
"""
Hook: check-pii-in-logs
Triggered: PreToolUse (before Write or Edit)

Blocks a write that passes personal data or secrets to a logger call in C# or Razor:
names, e-mail addresses, phone numbers, dates of birth, addresses, IP addresses,
passwords, API keys and tokens. See .claude/guardrails/security.md, rule 6.

Exit 0 = pass
Exit 2 = block (Claude sees the message on stderr and fixes the write)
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

SCANNED_EXTENSIONS = (".cs", ".razor")

# Matches `logger.LogWarning(`, `Log.Information(`, `LogError(` and similar calls.
LOG_CALL = r"\blog\w*\s*\("

PII_NAMES = (
    r"email|emailaddress|firstname|lastname|fullname|displayname|phone|phonenumber|"
    r"dateofbirth|birthdate|dob|iban|accountnumber|address|streetaddress|postalcode|zipcode|"
    r"ipaddress|remoteipaddress|clientip|password|secret|apikey|token|accesstoken|bearertoken"
)

PII_PATTERNS = [
    # A PII name used as a value or placeholder anywhere inside the call.
    re.compile(LOG_CALL + r"[^;]*?\b(?:" + PII_NAMES + r")\b", re.IGNORECASE),
    # Serializing a whole object that likely holds personal data: {@Request}, {@User}.
    re.compile(LOG_CALL + r"[^;]*?\{@(?:user|request|body|payload|headers|form)\}", re.IGNORECASE),
]


def new_text(tool_input: dict) -> str:
    parts = [tool_input.get("content") or "", tool_input.get("new_string") or ""]
    for edit in tool_input.get("edits") or []:
        parts.append(edit.get("new_string") or "")
    return "\n".join(part for part in parts if part)


def find_violations(content: str) -> list[str]:
    violations = []
    for line_number, line in enumerate(content.split("\n"), 1):
        stripped = line.strip()
        if stripped.startswith(("//", "*", "@*")):
            continue
        if any(pattern.search(line) for pattern in PII_PATTERNS):
            violations.append(f"  Line {line_number}: {stripped[:120]}")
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
    if not file_path.endswith(SCANNED_EXTENSIONS):
        sys.exit(0)

    violations = find_violations(new_text(tool_input))
    if not violations:
        sys.exit(0)

    print("🔴 GUARDRAIL VIOLATION: personal data or secrets in a log statement (security.md rule 6)")
    print(f"File: {tool_input.get('file_path')}")
    print("")
    for violation in violations:
        print(violation)
    print("")
    print("Fix: log entity IDs only (project slug, API key name, request ID).")
    print("Never log names, e-mail addresses, phone numbers, addresses, IP addresses,")
    print("passwords, keys or tokens, and never serialize a whole request or user object.")
    sys.exit(2)


if __name__ == "__main__":
    main()
