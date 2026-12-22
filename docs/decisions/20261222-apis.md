# APIs

Source: the base of the site; only Roel's decisions are here, from the autopilot questions.

## 1. How are side projects put together?

**Decision:** every side project is its own part inside one app (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** large, every project moves.

## 2. Who can call an API?

**Decision:** an API needs a key, unless it is on a tested list of public ones (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** small in code, but public access is hard to take back once others use it.

## 3. How are API keys kept?

**Decision:** keys are per project and per user, and the server keeps only a hash, a code from which the key can't be read back (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** every user needs a new key.

## 4. How many requests may a visitor send to an API?

**Decision:** at most 60 API requests a minute per visitor, and 1 MiB per request (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** easy, two settings.

## 5. Do the normal pages get a request limit?

**Decision:** no (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **No limit (chosen):** nobody behind one shared address gets blocked.
- 300 a minute per visitor: one more layer, more code, and a page for blocked visitors that must work too.

**Why:** the pages are light, have no login or database, and Cloudflare stands in front. **Undo:** easy.
