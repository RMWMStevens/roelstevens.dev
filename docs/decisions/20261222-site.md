# The site

Source: the base of the site; only Roel's decisions are here, from the autopilot questions.

## 1. What do the pages run in the browser?

**Decision:** plain pages, without JavaScript, cookies or visitor tracking (recommendation accepted under Roel's auto mode, 2026-12-22; a choice Claude made in September).

**Alternatives:** not recorded, to fill in with Roel.

**Why:** the review found nothing wrong with the choice. **Undo:** adding any of them loosens the security rules of the pages.

## 2. Do the four companies in the Salta text stay?

**Decision:** no, the text says "for and between companies" (chosen by Roel, 2026-12-22).

**Alternatives**
- **Leave the names out (chosen):** the text says less about the work.
- Keep the names: shows which companies, without knowing they agreed.

**Why:** it is not known whether they agreed. **Undo:** easy.

**Replaced by** [record 11](#11-which-texts-does-the-home-page-use) (2026-12-23): the text is new; the names still stay out.

## 3. Does the name Topigs Norsvin stay on the site?

**Decision:** yes (recommendation accepted under Roel's auto mode, 2026-12-22).

**Alternatives**
- **Keep it (chosen):** shows a real client of a school project.
- "A livestock breeding company": the linked repo still names them.

**Why:** the public repo of the school project names them already. **Undo:** easy.

## 4. Which projects does the home page show?

**Decision:** RSipe and RSVP, each a card with a short text, and no API project (chosen by Roel, 2026-12-22).

**Alternatives**
- **RSipe and RSVP (chosen):** the API pages still exist, but nothing links to them.
- Only the Hello sample: the advice at first.
- Hello next to RSipe and RSVP.
- No Hello, and nothing in its place.

**Why:** "Don't show API projects on the homepage, those are only for when I need them." **Undo:** easy.

**Replaced by** [record 12](#12-which-apps-does-the-home-page-show-and-where-do-the-cards-go) (2026-12-23): NetWorth joins, and RSVP and NetWorth link to their code on GitHub.

## 5. Does an API page get "Try it"?

**Decision:** yes, one example request to a public endpoint with its answer, checked by a test (chosen by Roel, 2026-12-22; also the advice).

**Alternatives**
- **"Try it" (chosen):** a visitor sees at once what the API does.
- Only the list of endpoints: less to keep right.

**Why:** it shows what the API does without reading the description. **Undo:** easy.

## 6. Does WindowsInstallAutomation get an entry under Selected work?

**Decision:** yes, as the first entry, with a text that says others can use it too: the defaults are safe, general settings, and the personal ones are opt-in (chosen by Roel, 2026-12-23).

**Alternatives:** No other options were weighed: Roel's wish.

**Why:** Roel wants others to be able to use the repo, with his personal settings opt-in. **Undo:** easy, one entry in `Content/Profile.cs`.

## 7. How can a visitor reach Roel?

**Decision:** by e-mail, info@roelstevens.dev, and no other address or phone number (chosen by Roel, 2026-12-23).

**Alternatives:** Not recorded, to fill in with Roel.

**Why:** "I want some kind of contact information on the website"; Roel named the address himself. **Undo:** easy, but spam robots may have read the address.

## 8. Where do the address and the home town stand?

**Decision:** in a Contact section at the bottom of the home page (chosen by Roel, 2026-12-23).

**Alternatives**
- **A Contact section at the bottom (chosen):** a quiet header, but a visitor scrolls to the end.
- In the header, as a line under the role and a button (the advice): visible at once, but two lines of buttons on a phone.

**Why:** Roel gave no reason. **Undo:** easy.

## 9. Which place does the site name?

**Decision:** "Drempt, Gelderland", never a street or house number (Roel, 2026-12-23).

**Alternatives:** No other options were weighed: Roel's wish.

**Why:** it is on his LinkedIn too. **Undo:** easy.

## 10. What does the site say about hobbies?

**Decision:** scout leader and percussion instructor, without club or place names (Roel, 2026-12-23).

**Alternatives:** No other options were weighed: Roel's wish.

**Why:** "just percussion instructor, not where I do this". **Undo:** easy.

## 11. Which texts does the home page use?

**Decision:** all of draft 2 of the new site texts, written with Claude; NativeBlack and Battleships v2 go (chosen by Roel, 2026-12-23).

**Alternatives:** Not recorded, to fill in with Roel.

**Why:** the old texts came from the CV of 2023. **Undo:** easy.

**Replaces** [record 2](#2-do-the-four-companies-in-the-salta-text-stay).

## 12. Which apps does the home page show, and where do the cards go?

**Decision:** RSipe, RSVP and NetWorth, each a card; RSVP and NetWorth link to their code on GitHub (chosen by Roel, 2026-12-23).

**Alternatives** for the links:
- **Both (chosen, also the advice):** all cards work the same way and the code can be read.
- Only RSVP: NetWorth is still mostly empty screens.
- Neither: a link only once there is something to install.

**Why:** both repos are public now. API projects still stay off the home page. **Undo:** easy.

**Replaces** [record 4](#4-which-projects-does-the-home-page-show).

## 13. In which order are the sections?

**Decision:** Apps, Experience, Education, Selected work, Contact (chosen by Roel, 2026-12-23).

**Alternatives**
- **The order of the draft (chosen, also the advice):** the current job comes before older work.
- Today's order: Selected work second.

**Why:** Roel gave no reason. **Undo:** easy.

## 14. Does the tagline show on the page?

**Decision:** no, only in the description for search engines (chosen by Roel, 2026-12-23).

**Alternatives**
- **Only for search engines (chosen, also the advice):** "software engineer" is already there twice.
- Also in the header: one line more.

**Why:** Roel gave no reason. **Undo:** easy.

## 15. Does the site get a Dutch page now?

**Decision:** no: first a language button that says "Coming soon"; Roel rewrites the Dutch texts himself (chosen by Roel, 2026-12-23).

**Alternatives**
- **Wait for Roel's own texts (chosen):** the button shows "Coming soon" until then.
- Claude's texts as they are (the advice): a Dutch page now, with writing Roel finds clumsy.
- A more formal second draft: still not Roel's own words.

**Why:** "I think the writing is a little clumsy." **Undo:** easy.

## 16. How does a visitor get Dutch, once it exists?

**Decision:** with a button only: `/` stays English and `/nl` is Dutch (chosen by Roel, 2026-12-23; also the advice).

**Alternatives**
- **A button only (chosen, the advice):** a shared link always shows the same page.
- The button plus the browser's language: a redirect, and English needs `/en` too.

**Why:** Roel gave no reason. **Undo:** easy.
