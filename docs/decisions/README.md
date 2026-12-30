# Decision records

One page per topic, one record per question that was settled: the question, what was chosen, the other options, and why. A friend can read it and say whether they agree, without reading code.

Each record is short but exact: every number, price, date and name stays, and the prose around them goes. It is at most 1,000 characters, from its heading to its last line. It has:

- **Heading:** the question in plain words, on one line, numbered from 1 on its page, in the order the records were added (a new record goes at the end).
- **Decision:** one sentence: what was chosen, who chose, the date.
- **Alternatives:** one bullet per option, the chosen one first and marked "(chosen)": what it is, and its trade-off. When the options were not recorded, one line: "Not recorded, to fill in with Roel." When none were weighed, one line: "No other options were weighed: Roel's wish."
- **Why:** one or two sentences.
- **Undo:** what changing it later costs, in a few words.

A friend who reviews can add a line `Review: {name} agrees / disagrees / comment` under a record.

Only Roel's decisions are recorded. "Recommendation accepted under Roel's auto mode" means Roel let Claude take its own recommendations for a few hours, and did not pick that one himself. The small choices Claude makes alone are not recorded.

## Pages and links

Files are named `yyyyMMdd-{topic}.md`, after the day of the topic's first decision. There is one file per topic: a later decision goes into the same page, with its own date. A topic page stays at or under 15,000 bytes.

A link to another record has its number, its page title and the anchor of its heading.

When a later record replaces one, the old record gets a line `**Replaced by** {link} ({date}): {what changed}.` and the new one `**Replaces** {link}.` The old record keeps its text.

## Pages

| Page | Topic |
|---|---|
| [20261222-apis.md](20261222-apis.md) | How side projects and their APIs are built, keys, limits |
| [20261222-site.md](20261222-site.md) | What the pages use and what they say |
| [20261222-look.md](20261222-look.md) | The look and the logo |
| [20261222-hosting.md](20261222-hosting.md) | The server: .NET, Cloudflare, locks and limits |
| [20261222-delivery-and-ci.md](20261222-delivery-and-ci.md) | How a change reaches the server: merging, CI, versions, the deploy key; who may reuse the code |
| [20261222-claude-and-review.md](20261222-claude-and-review.md) | The first review of the site and Claude's rules in this repo |
| [20261223-nerd-version.md](20261223-nerd-version.md) | The hidden nerd version of the home page |
| [20261223-wiki-from-docs.md](20261223-wiki-from-docs.md) | The wiki generated from the docs, on each push to main that changes them |
| [20261223-app-logos.md](20261223-app-logos.md) | The project logos on the home page |
| [20261225-app-pages.md](20261225-app-pages.md) | A page per app: where the cards go, addresses, pictures, texts, the popups |
| [20261225-ai-and-principles.md](20261225-ai-and-principles.md) | The pages about how he builds with AI and about his principles |
| [20261225-top-nav-bar.md](20261225-top-nav-bar.md) | The bar at the top of every page, the header around it and the look of the nerd version's hint |
| [20261226-readme-style.md](20261226-readme-style.md) | The style of the READMEs: his own words, every fact kept |
| [20261226-decision-records.md](20261226-decision-records.md) | The decision record pages themselves: their size limit |
| [20261226-dutch-version.md](20261226-dutch-version.md) | The Dutch version of the site: its texts, the button, the addresses |
| [20261226-musikeys-page.md](20261226-musikeys-page.md) | The MusiKeys page: its card, links, pictures and what it never mentions |
| [20261227-hardware-pages.md](20261227-hardware-pages.md) | The hardware page and its place in the bar |
| [20261227-undimoled-page.md](20261227-undimoled-page.md) | The UndimOLED page |
| [20261229-nerd-version-texts.md](20261229-nerd-version-texts.md) | How the nerd version writes the page's texts: the popups, the accents, the dashes, the titles |
| [20261230-agents-md.md](20261230-agents-md.md) | Which file holds the repo's rules for the AI tools |
