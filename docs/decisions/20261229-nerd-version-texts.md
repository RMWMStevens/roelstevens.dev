# How the nerd version writes the page's texts

Source: Roel's answer of 2026-12-29 to the comparison of the nerd version with the home page; only Roel's decisions are here.

## 1. Does the nerd version explain the terms the page explains?

**Decision:** yes, with the same popups as the home page, at least at the first occurrence of each term on the page (Roel, 2026-12-29).

**Alternatives**
- **The same popups, at the first occurrence (chosen):** his words: "Address point 4 (mainly on the first occurrence of term per page)".
- Leave them out, as the first build did (a chat's choice, 2026-12-28).
- Explain every occurrence of a term.

**Why:** the words themselves were already drawn; only the explanations were missing. **Undo:** easy, the overlays go with the script.

**Adds to** [record 24 of the nerd version page](20261223-nerd-version.md#24-what-does-the-nerd-version-say): the real texts, now with their explanations.

## 2. Does the Dutch nerd version keep the accents?

**Decision:** yes: efficiëncie, privé, financiën, één stand as the page writes them (Roel, 2026-12-29).

**Alternatives**
- **Keep the accents (chosen):** his words: point 6 of the comparison.
- Strip them, as the first build did (a chat's choice): only plain ASCII was drawn.
- Draw "één" as "1", as the comparison advised.

**Why:** without the accent "één vaste vorm" becomes "een vaste vorm", and the word changes meaning. **Undo:** easy, one normalization in `nerd.js`.

## 3. Which dash stands where the page had an en dash?

**Decision:** a plain "-" in both versions, on the home page and on every other page of the site (Roel, 2026-12-29).

**Alternatives**
- **A plain "-" everywhere (chosen):** his words: "I want '-' in both".
- Keep the en dash on the page and draw "-" only in the nerd version.

**Why:** one sign in both versions, so the two never differ. **Undo:** easy, the texts in `Profile.cs`, `AppPages.cs` and `HardwareStory.cs`.

## 4. How are the section titles written in the nerd version?

**Decision:** the same way as the home page shows them; the nerd version does not put them in capitals (Roel, 2026-12-29).

**Alternatives**
- **As the page shows them (chosen):** his words: "make 8 consistent".
- In capitals, as the first mockup had them.

**Why:** the two versions write the same words the same way. **Undo:** easy, one call in `nerd.js`.

## 5. What stays as it was?

**Decision:** the hint, the top bar, the language button, the footer and the name art stay out of the nerd version, and the typed sentences and `/exit` stay as they are (Roel, 2026-12-29).

**Alternatives**
- **Leave them (chosen):** points 1, 2, 3, 5 and 9 were not picked; "10 is already how I want it".
- Draw them too.

**Why:** those were choices of his own or of earlier chats that he did not reopen. **Undo:** easy.
