# Claude and review

Source: the base of the site; only Roel's decisions are here, from the autopilot questions.

## 1. Review the first version of the site, or start over?

**Decision:** review it, fix the points, and merge it as the base; the new look follows on its own (chosen by Roel, 2026-12-22).

**Alternatives**
- **Review it (chosen):** keeps the work, and the new look comes later.
- Start over from the decisions: about the same code again.

**Why:** the base is sound. **Undo:** not after the merge.

## 2. Which of the repo's own Claude rules and checks stay?

**Decision:** only what Roel's general rules lack: the site's security, structure and test rules, and the checks that block secrets and dangerous commands (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **Keep only what is unique (chosen):** one copy of each rule; a PC without Roel's general rules has less.
- Remove them all: nothing then blocks a push to the main branch or a login on the server.
- Keep all and fix the gaps: two copies that drift apart.

**Why:** no two copies of a rule, and the site keeps its own protection. **Undo:** easy, the history has them.

## 3. May the rules on personal data change?

**Decision:** yes, in both rule files, in the same PR as the site (chosen by Roel, 2026-12-23).

**Alternatives**
- **Change both (chosen, also the advice):** the rules match what the site shows.
- Leave them: the rules then forbid what the site shows.

**Why:** the rules must match what Roel wants to be public. **Undo:** easy.

## 4. How does a change get its security check, with `/security-review` switched off?

**Decision:** a security pass by a fresh subagent takes its place; the built-in command does not run (chosen by Roel, 2026-12-23).

**Alternatives**
- **The subagent pass (chosen):** nothing switched off is switched on again.
- Run the built-in once, switched on for that run only (the advice): a second check, against Roel's choice to have it off.

**Why:** Roel only wants their own commands and skills run, and switched the built-in ones off on purpose. **Undo:** easy, one line in `CLAUDE.md`.

## 5. The new texts tell more than the rules on personal data list. What gives way?

**Decision:** the rules widen and the texts stay: Roel's age in a story, family and a partner without names, and Roel's computers and home servers, never how much the home servers store or how many drives they have (chosen by Roel, 2026-12-28; also the advice).

**Alternatives**
- **Widen the rules, keep the texts (chosen, the advice):** the rules match what the site shows.
- Keep the texts, leave the rules: the site and the rules disagree.
- Take those mentions out: Roel's own words change.

**Why:** no reason given. **Undo:** easy for the rules; what is once public stays seen.
