# Writing Style Guardrail

> **Scope**: every word a person reads: chat replies, questions, commit messages, PR titles and descriptions, docs, site text, and **comments in source code**.
> **Goal**: plain, concise language that a fluent non-native reader understands the first time.
> **Language**: chat with Roel in **Dutch**. Everything in the repo is **English**: code, comments, commits, PRs, docs and site text.

This is a rule about *language*, not *content*. Keep every fact, number and caveat; say them in simpler words.

## The principle

Hard words are fine when they are the accurate ones. This is not "dumb it down"; it is "don't use a harder word than the meaning needs". The test for any sentence or name: **could this be said more plainly without losing meaning?** If yes, say it plainly.

Plain writing is also a review tool. Dense wording hides mistakes, because the reader is busy decoding the words. Plain wording shows what the code or the summary actually claims, so a wrong detail stands out.

---

## The bar

1. **Short sentences.** One idea per sentence.
2. **Common words.** `use`, not `utilise`; `then`, not `subsequently`; `about`, not `regarding`; `start`, not `initiate`; `to`, not `in order to`; `enough`, not `sufficient`.
3. **Say who does what.** Active voice with a named subject: "The host maps the routes", not "The routes are mapped".
4. **No filler.** Cut "please note that", "it is worth mentioning", "as previously stated".
5. **Plain over clever.** No analogies, metaphors, invented terms or idioms.
6. **Use the word the codebase already uses.** If the code says `project`, don't switch to `module` or `app` in prose.
7. **Define or drop jargon.** Explain a term the first time, or use a plain word.
8. **Keep the meaning.** Simpler wording must not drop a fact, a number, a caveat or an `⚠️ UNCERTAIN` marker.

## Commit subjects and PR titles

Titles are labels you scan, not sentences you read:
- One line, imperative, in English: `Add API key authentication`, `Fix 404 for unknown project slugs`.
- Leave out articles and filler words when the line reads the same without them.
- Always say what changed. Avoid vague verbs (`Update stuff`, `Optimize code`).

## Code comments

- As short as possible. Only write what the code does not already say: the rule, the *why*, the caveat.
- `Returns` by default; `Yields` only for iterators (`yield return`).
- Everyday words: `same as` / `matches`, not `mirrors`; `groups`, not `aggregates`.
- These wording rules come on top of `standards.md` rules 6–8, which say *what* a comment may contain.

## Quick word swaps

*(Hook-enforced in code comments by `check-comment-rules.py`.)*

| Formal | Plain |
|---|---|
| utilise / leverage | use |
| subsequently / thereafter | then / after |
| in order to | to |
| facilitate | help / let / make |
| regarding | about |
| initiate | start |
| sufficient | enough |
| the majority of | most |
| mirrors | same as / matches |
| aggregates | groups |
| normalises | handles / treats |
| prior to | before |
| in the event that | if |
| approximately | about |

---

## Self-check

- [ ] Could a fluent non-native reader understand each sentence on the first read?
- [ ] Short sentences, common words, active voice?
- [ ] No filler, idioms or analogies?
- [ ] Every fact, number and caveat still there?
- [ ] Chat in Dutch; repo text in English?
