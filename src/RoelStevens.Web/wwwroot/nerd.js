// The nerd version of the home page, behind three taps on the top bar.
// The ASCII page reads its texts from the page. Only `swaps` repeats some: change a phrase there
// too, in both languages, when you edit it in Profile.cs or PageFrame.razor.

// The language of the page (<html lang>) decides the words below.
const dutch = document.documentElement.lang === 'nl';

const thinkTime = 3000;
const clicksToBreak = 3;
// Whole again within 3 seconds of the last tap: the pieces slide back at 2.6 s, all is whole at 2.9 s.
const healAfter = 2600;
// A press held this long speeds the show up instead of skipping it.
const holdMs = 300;
const holdRate = 4;
// The logo breaks into seven sectors around one ring, hit right of centre and above the middle.
const crackSectors = 7;
const crackRing = 0.45;
const hitX = 0.56, hitY = 0.44;
// What the first and the second tap break. Words: the share of the words on the first screen in the
// nerd mono font; of those, `noisy` get symbols in place of `letters` of their letters, and `hot`
// are red. Water: the share of the line as ---. Cards: how many get an edge. Strips of the page,
// at most `high` px tall, slide sideways by `shift` px.
const damage = [
    { words: 0.15, noisy: 0.4, letters: 0.25, hot: 0.15, water: 0.35, cards: 1, strips: 3, high: 30, shift: [8, 16], alarm: 'alarm faint' },
    { words: 0.4, noisy: 0.5, letters: 0.3, hot: 0.15, water: 0.9, cards: Infinity, strips: 7, high: 46, shift: [14, 44], alarm: 'alarm' },
];
const noise = '#%@$&*/\\=+<>?!01';
// What the first and the second tap make the page say. `real` is a text of the page: a test checks
// that each one stands in its place. `last` is one word after `words`, in bold.
const swapsEnglish = [
    { tap: 1, where: '.hint', real: "don't tap me", words: "don't tap me", last: 'twice' },
    { tap: 1, where: '.intro p', real: 'the tech guy', words: 'the patient guy' },
    { tap: 1, where: '.intro p', real: 'optimising', words: 'dismantling' },
    { tap: 2, where: '.hint', real: "don't tap me", words: "don't tap me", last: 'again', red: true },
    { tap: 2, where: '.role', real: 'Software Engineer', words: 'I Warned You', red: true },
    { tap: 2, where: '.intro p', real: 'in performance and efficiency', words: "in people who can't read", red: true },
    { tap: 2, where: '.intro p', real: 'Claude Code and Vibe write most of the code', words: 'Claude has stopped answering me', red: true },
];
const swapsDutch = [
    { tap: 1, where: '.hint', real: 'klik niet hier!', words: 'klik niet', last: 'twee keer!' },
    { tap: 1, where: '.intro p', real: 'de computerman', words: 'de geduldige man' },
    { tap: 1, where: '.intro p', real: 'optimaliseren', words: 'slopen' },
    { tap: 2, where: '.hint', real: 'klik niet hier!', words: 'klik niet', last: 'nog een keer!', red: true },
    { tap: 2, where: '.role', real: 'Software Engineer', words: 'Ik Had Je Gewaarschuwd', red: true },
    { tap: 2, where: '.intro p', real: 'in performance en efficiëntie', words: 'in mensen die niet kunnen lezen', red: true },
    { tap: 2, where: '.intro p', real: 'Claude Code en Vibe schrijven de meeste code', words: 'Claude geeft me geen antwoord meer', red: true },
];
const swaps = dutch ? swapsDutch : swapsEnglish;

// The sentences the show types, in the language of the page. They keep their accents, as the
// drawing does too (plain below). The first sentence types in three parts, with its pauses.
const sentences = dutch
    ? { first: ['Gefeliciteerd', '...', ' Je hebt het gevonden!'], second: 'Je kon het gewoon niet laten, hè?' }
    : { first: ['Congratulations', '...', ' You figured it out!'], second: "You just couldn't resist, could you?" };

const calm = matchMedia('(prefers-reduced-motion: reduce)');
const brand = document.querySelector('.home .brand');
const bar = document.querySelector('header.band');
const random = (low, high) => low + Math.random() * (high - low);

function shuffle(list) {
    for (let i = list.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [list[i], list[j]] = [list[j], list[i]];
    }
    return list;
}

function element(tag, className, parent, text = '') {
    const made = document.createElement(tag);
    made.className = className;
    made.textContent = text;
    parent?.append(made);
    return made;
}

/* ---------- Breaking the logo into pieces, and copies of the page for the strips and the void ---------- */

// Cracks run from one point outwards. Returns the pieces that lie inside the box, as polygons.
function crack(width, height, x, y) {
    const reach = Math.hypot(Math.max(x, width - x), Math.max(y, height - y));
    const radii = [0, crackRing, 1.5];
    const corners = radii.map((ring, r) => Array.from({ length: crackSectors }, (_, s) => {
        const angle = (s + (r ? random(-0.3, 0.3) : 0)) / crackSectors * 2 * Math.PI;
        const distance = reach * ring * (r === 1 ? random(0.75, 1.25) : 1);
        return [x + Math.cos(angle) * distance, y + Math.sin(angle) * distance];
    }));
    const pieces = [];
    for (let r = 0; r < radii.length - 1; r++) {
        for (let s = 0; s < crackSectors; s++) {
            const next = (s + 1) % crackSectors;
            const polygon = [corners[r][s], corners[r + 1][s], corners[r + 1][next], corners[r][next]];
            const [xs, ys] = [polygon.map(p => p[0]), polygon.map(p => p[1])];
            const left = Math.max(0, Math.min(...xs)), top = Math.max(0, Math.min(...ys));
            const right = Math.min(width, Math.max(...xs)), bottom = Math.min(height, Math.max(...ys));
            if (right > left && bottom > top) {
                pieces.push({ polygon, left, top, right, bottom, sector: s });
            }
        }
    }
    return pieces;
}

// Cuts one piece out of a copy: a shard of the logo, or one half of the page. A piece is only as big as its polygon, so each stays cheap to draw.
function cut(piece, copy, parent) {
    const { polygon, left, top, right, bottom } = piece;
    const shard = element('span', 'shard', parent);
    Object.assign(shard.style, { left: `${left}px`, top: `${top}px`, width: `${right - left}px`, height: `${bottom - top}px` });
    shard.style.clipPath = `polygon(${polygon.map(([x, y]) => `${x - left}px ${y - top}px`).join(',')})`;
    copy.style.translate = `${-left}px ${-top}px`;
    shard.append(copy);
    return Object.assign(shard, { piece, middle: [(left + right) / 2, (top + bottom) / 2] });
}

// A copy of what is on the screen now, down to `bottom`, for one piece of the page.
function copyOfPage(pageWidth, bottom = innerHeight) {
    const copy = element('div', 'copy', null);
    // Tab and screen readers skip the copies: they are only a picture of the page (WCAG 4.1.2).
    copy.inert = true;
    copy.style.width = `${pageWidth}px`;
    for (const part of document.querySelectorAll('body > header, body > main')) {
        const twin = part.cloneNode(true);
        // What starts below the picture is not in it.
        [...part.children].forEach((child, i) => {
            if (child.getBoundingClientRect().top > bottom) {
                twin.children[i].hidden = true;
            }
        });
        for (const named of [twin, ...twin.querySelectorAll('[id]')]) {
            named.removeAttribute('id');
        }
        copy.append(twin);
    }
    return copy;
}

/* ---------- The logo ---------- */

let clicks = 0, healing, shards = [], broken;

function breakLogo() {
    const { offsetWidth: width, offsetHeight: height } = brand;
    broken = element('span', 'broken', brand.parentElement);
    shards = crack(width, height, width * hitX, height * hitY).map(piece => {
        const copy = brand.cloneNode();
        copy.style.width = `${width}px`;
        return cut(piece, copy, broken);
    });
    brand.classList.add('gone');
}

// Every hit moves the pieces further from the point where the logo was hit.
function moveShards(hit) {
    const [x, y] = [brand.offsetWidth * hitX, brand.offsetHeight * hitY];
    for (const shard of shards) {
        const angle = Math.atan2(shard.middle[1] - y, shard.middle[0] - x);
        const side = shard.piece.sector < 3 ? 1 : -1;
        const distance = hit === 1 ? 2.5 : random(5, 9);
        shard.style.transform = `translate(${Math.cos(angle) * distance}px, ${Math.sin(angle) * distance}px) rotate(${hit === 1 ? side * 2.5 : random(-9, 9)}deg)`;
    }
}

function healLogo() {
    clearTimeout(healing);
    clicks = 0;
    broken?.remove();
    broken = null;
    brand.classList.remove('gone');
    healDamage();
}

/* ---------- The damage: new words, broken words, --- over the water, card edges and torn strips ---------- */

// Each parent whose text a tap split keeps its original child nodes and their text,
// so healing puts the exact HTML back.
const glitchSaved = new Map();
// The wrapper of each real phrase of `swaps`, and the height its place had before the first tap.
const wrapped = new Map(), heights = new Map();

// The place on the page that holds the real phrase of a swap.
const placeOf = ({ where, real }) => [...document.querySelectorAll(`body > :is(header, main) ${where}`)].find(place => place.textContent.includes(real));

// Keeps each place's height. Before the first tap changes the page: a read after a change would
// lay the page out again. offsetHeight, as the box around a turned place grows with its width.
function measurePlaces() {
    for (const place of swaps.map(placeOf)) {
        if (place) {
            heights.set(place, place.offsetHeight);
        }
    }
}

// Wraps each real phrase of `swaps` in a span of its own.
function wrapPhrases() {
    for (const swap of swaps) {
        const place = placeOf(swap), { real } = swap;
        if (!place || wrapped.has(real))
            continue;
        const walker = document.createTreeWalker(place, NodeFilter.SHOW_TEXT);
        for (let node = walker.nextNode(); node; node = walker.nextNode()) {
            const start = node.data.indexOf(real);
            if (start < 0)
                continue;
            const span = wrapWord({ node, start, end: start + real.length, word: real });
            span.className = 'swap';
            wrapped.set(real, span);
            break;
        }
    }
}

// Longer words must not push the page down, and shorter ones must not pull it up. It runs before
// the glitches pick their words, and again after them, as their spans can wrap a line differently.
// The places are handled together, as each round lays the page out once.
function keepHeights() {
    for (const [place, high] of heights) {
        place.style.minHeight = `${high}px`;
    }
    // At most two rounds of 0.6 px a call: a place that still does not fit keeps the extra line.
    for (let round = 0; round < 2; round++) {
        const higher = [...heights].filter(([place, high]) => place.offsetHeight > high);
        if (!higher.length)
            return;
        for (const [place] of higher) {
            place.style.letterSpacing = `${(parseFloat(place.style.letterSpacing) || 0) - 0.6}px`;
        }
    }
}

// Puts the new words of this tap on the page. A screen reader keeps the real words: the new
// ones are only drawn. The first tap also wraps the phrases of the second one, so that the
// glitches leave them whole.
function changeWords(tap) {
    if (tap === 1) {
        wrapPhrases();
    }
    for (const { tap: from, real, words, last, red } of swaps) {
        const span = wrapped.get(real);
        if (from > tap || !span)
            continue;
        const drawn = element('span', red && !last ? 'drawn red' : 'drawn', null, words);
        drawn.setAttribute('aria-hidden', 'true');
        if (last) {
            drawn.append(' ', element('b', red ? 'red' : '', null, last));
        }
        span.replaceChildren(element('span', 'real', null, real), drawn);
    }
    keepHeights();
}

// Words on the first screen that a tap can turn into the nerd version's mono font.
function glitchCandidates() {
    const found = [];
    for (const root of document.querySelectorAll('body > header, body > main')) {
        const inHeader = root.tagName === 'HEADER';
        const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT, {
            acceptNode: node => {
                const parent = node.parentElement;
                if (!parent || !node.textContent.trim())
                    return NodeFilter.FILTER_REJECT;
                if (parent.closest('.glitch, .swap, .water, .ascii-edge, script, style'))
                    return NodeFilter.FILTER_REJECT;
                // Only what is rendered and starts on the first screen, where a tap scrolls to: the
                // words of the rest of the page need no measuring.
                // A name that only a screen reader reads has a box of 1 px.
                const box = parent.getClientRects()[0];
                if (!box || box.width <= 1 || box.top + scrollY > innerHeight)
                    return NodeFilter.FILTER_REJECT;
                return NodeFilter.FILTER_ACCEPT;
            },
        });
        for (let node = walker.nextNode(); node; node = walker.nextNode()) {
            for (const match of node.textContent.matchAll(/\S+/g)) {
                const range = document.createRange();
                range.setStart(node, match.index);
                range.setEnd(node, match.index + match[0].length);
                const rects = range.getClientRects();
                // A word broken over two lines (the mail address) cannot keep its width, and a word
                // below the first screen is not seen after a tap, which scrolls to the top.
                if (rects.length === 1 && rects[0].bottom + scrollY <= innerHeight) {
                    found.push({ node, start: match.index, end: match.index + match[0].length, word: match[0], inHeader });
                }
            }
        }
    }
    return found;
}

// Picks words at random, one in the header and one below it first.
function pickWords(candidates, wanted) {
    shuffle(candidates);
    const first = [candidates.find(c => c.inHeader), candidates.find(c => !c.inHeader)].filter(Boolean);
    return [...first, ...candidates.filter(c => !first.includes(c))].slice(0, Math.max(0, wanted));
}

// Symbols in place of some letters of a word, at least one.
function noiseFor(word, share) {
    const letters = [...word];
    for (const place of shuffle([...letters.keys()]).slice(0, Math.max(1, Math.round(letters.length * share)))) {
        letters[place] = noise[Math.floor(Math.random() * noise.length)];
    }
    return letters.join('');
}

// Wraps one word or phrase in a span of its own.
function wrapWord({ node, start, end, word }) {
    const parent = node.parentElement;
    if (!glitchSaved.has(parent)) {
        glitchSaved.set(parent, [...parent.childNodes].map(child => ({ node: child, data: child.nodeType === Node.TEXT_NODE ? child.data : null })));
    }
    node.splitText(end);
    const held = node.splitText(start);
    const span = element('span', '', null, word);
    held.replaceWith(span);
    return span;
}

function breakWords({ words, noisy, letters, hot }) {
    const candidates = glitchCandidates();
    const have = [...document.querySelectorAll('body > header .glitch, body > main .glitch')];
    // The shares count both taps, so the second tap keeps what the first one broke.
    const broken = Math.round((candidates.length + have.length) * words);
    const picks = pickWords(candidates, broken - have.length);
    const toNoise = Math.round(broken * noisy) - have.filter(span => span.classList.contains('noisy')).length;
    const toHot = Math.round(broken * hot) - have.filter(span => span.classList.contains('hot')).length;
    shuffle([...picks]).forEach((pick, i) => {
        pick.noisy = i < toNoise;
        pick.hot = pick.noisy && i < toHot;
    });
    // Group the picks by text node and cut the last word first, so the offsets stay valid.
    const byNode = new Map();
    for (const pick of picks) {
        if (!byNode.has(pick.node)) {
            byNode.set(pick.node, []);
        }
        byNode.get(pick.node).push(pick);
    }
    const made = [];
    for (const group of byNode.values()) {
        group.sort((a, b) => b.start - a.start);
        for (const pick of group) {
            made.push([wrapWord(pick), pick]);
        }
    }
    // The mono font must keep the word's width, so nothing on the page moves. The widths are read
    // from the spans before and after the font changes, as WebKit rounds the width of a text range
    // to whole pixels, and in batches, so the page is laid out twice and not once per word.
    const widthOf = ([span]) => span.getBoundingClientRect().width;
    const own = made.map(widthOf);
    // A paragraph with new words may have tighter letters: the word's own spacing comes on top.
    const spaced = made.map(([span]) => parseFloat(getComputedStyle(span).letterSpacing) || 0);
    for (const [span] of made) {
        span.className = 'glitch';
    }
    const mono = made.map(widthOf);
    made.forEach(([span, pick], i) => {
        span.style.letterSpacing = `${spaced[i] + (own[i] - mono[i]) / pick.word.length}px`;
        // A zero line height keeps the taller metrics of the mono font from growing the line box; the
        // block's own strut keeps the line whole.
        span.style.lineHeight = '0';
        if (pick.noisy) {
            span.classList.add('noisy');
            span.classList.toggle('hot', pick.hot);
            span.dataset.noise = noiseFor(pick.word, letters);
        }
    });
}

// Lays --- over the water line, in slots spread over its width.
function breakWater(share) {
    const water = document.querySelector('.water');
    const probe = element('span', 'dash', water, '---');
    const places = Math.max(2, Math.floor(water.clientWidth / (probe.offsetWidth + 4)));
    probe.remove();
    const used = [...water.querySelectorAll('.dash')].map(dash => Number(dash.dataset.place));
    const free = shuffle([...Array(places).keys()].filter(place => !used.includes(place)));
    for (const place of free.slice(0, Math.max(0, Math.round(places * share) - used.length))) {
        const left = place / (places - 1) * 100;
        const dash = element('span', 'dash', water, '---');
        dash.dataset.place = place;
        dash.style.left = `${left}%`;
        // Shifted back by the same share of its own width, so it never sticks out past the line.
        dash.style.translate = `-${left}%`;
    }
}

// Returns how wide one letter of the parent's mono font is.
function letterWidth(parent) {
    const probe = element('span', '', parent, '0'.repeat(50)), { width } = probe.getBoundingClientRect();
    probe.remove();
    return width / 50;
}

// Draws the edge of cards on the first screen in the letters of the nerd version: +-----+
function breakCards(count) {
    const onScreen = [...document.querySelectorAll('body > main .panel')].filter(card => card.getBoundingClientRect().top + scrollY < innerHeight);
    // A second tap asks for all cards, so those that have an edge already are just left out.
    const whole = shuffle(onScreen.filter(card => !card.querySelector(':scope > .ascii-edge')));
    const picked = whole.slice(0, count);
    if (!picked.length)
        return;
    const sizes = picked.map(card => [card.clientWidth, card.clientHeight]);
    const lineHeight = parseFloat(getComputedStyle(document.documentElement).fontSize);
    const edges = picked.map(card => element('span', 'ascii-edge', card));
    const letter = letterWidth(edges[0]);
    edges.forEach((edge, i) => {
        const [width, height] = sizes[i], cols = Math.floor(width / letter), rows = Math.floor(height / lineHeight);
        const end = `+${'-'.repeat(cols - 2)}+`;
        edge.setAttribute('aria-hidden', 'true');
        edge.textContent = [end, ...Array(rows - 2).fill(`|${' '.repeat(cols - 2)}|`), end].join('\n');
        edge.style.letterSpacing = `${width / cols - letter}px`;
        edge.style.lineHeight = `${height / rows}px`;
    });
}

// Strips of the page slide sideways, as in a torn picture, and red comes in from the edges.
function tear({ strips, high, shift: [least, most], alarm }) {
    const pageWidth = document.documentElement.clientWidth, step = innerHeight / strips;
    // A strip that slides sideways cuts a line of text in two, so none lies over a line of a new word.
    const taken = [...document.querySelectorAll('body > :is(header, main) .drawn')]
        .flatMap(drawn => [...drawn.getClientRects()])
        .map(box => [box.top + scrollY - 2, box.bottom + scrollY + 2]);
    const free = (top, height) => taken.every(([from, to]) => top + height < from || top > to);
    const places = Array.from({ length: strips }, (_, i) => {
        const height = random(14, high);
        const top = Math.max(0, (i + random(0.15, 0.85)) * step - height / 2);
        // On a new word, or on a strip before it, it moves to the nearest free place, or is left
        // out when there is none.
        for (let away = 0; away < innerHeight; away += 4) {
            const near = [top - away, top + away].find(other => other >= 0 && (!away || other + height <= innerHeight) && free(other, height));
            if (near !== undefined) {
                taken.push([near, near + height]);
                return { height, top: near };
            }
        }
        return null;
    }).filter(Boolean);
    // All copies first: a strip in the page would make the next copy lay out the page again. A copy
    // hides the sections that start below its strip, so there is less to lay out.
    const copies = places.map(({ top, height }) => copyOfPage(pageWidth, top + height));
    copies.forEach((copy, i) => {
        const { top, height } = places[i];
        const strip = element('div', 'tear', document.body);
        strip.setAttribute('aria-hidden', 'true');
        Object.assign(strip.style, { top: `${top}px`, height: `${height}px` });
        copy.style.translate = `${(i % 2 ? 1 : -1) * random(least, most)}px ${-top}px`;
        strip.append(copy);
    });
    element('div', alarm, document.body).setAttribute('aria-hidden', 'true');
}

// The strips and the red lie over the page; they go before the next tap and when it heals.
function removeTear() {
    for (const part of document.querySelectorAll('body > .tear, body > .alarm')) {
        part.remove();
    }
}

function healDamage() {
    removeTear();
    for (const [parent, saved] of glitchSaved) {
        for (const { node, data } of saved) {
            if (data !== null) {
                node.data = data;
            }
        }
        parent.replaceChildren(...saved.map(({ node }) => node));
    }
    glitchSaved.clear();
    for (const place of heights.keys()) {
        place.removeAttribute('style');
    }
    heights.clear();
    wrapped.clear();
    for (const part of document.querySelectorAll('body > header .dash, body > main .ascii-edge')) {
        part.remove();
    }
}

function shake(strength) {
    if (calm.matches)
        return;
    const steps = [0, -1, 1, -0.8, 0.7, -0.4, 0.2, 0].map(step => ({ transform: `translate(${step * strength}px, ${step * step * strength / 3}px) rotate(${step * strength / 2}deg)` }));
    brand.parentElement.animate(steps, { duration: 420 });
}

function hit(event) {
    event.preventDefault();
    clicks++;
    scrollTo({ top: 0, behavior: calm.matches || clicks === clicksToBreak ? 'instant' : 'smooth' });
    clearTimeout(healing);
    // Before the next copies of the page are made, for the next strips or for the void.
    removeTear();
    if (clicks === 1) {
        measurePlaces();
        breakLogo();
    }
    if (clicks < clicksToBreak) {
        // The first two taps also break the rest of the page; the second tap adds more.
        const tap = damage[clicks - 1];
        // The words first, so the glitches, card edges and strips are made of the changed page.
        changeWords(clicks);
        breakWords(tap);
        keepHeights();
        breakWater(tap.water);
        breakCards(tap.cards);
        moveShards(clicks);
        // Last, so the strips show the page as it now is.
        tear(tap);
        shake(clicks * 5);
        healing = setTimeout(() => {
            // The pieces slide back first; the transition is in the style sheet.
            for (const shard of shards) {
                shard.style.transform = 'none';
            }
            healing = setTimeout(healLogo, 300);
        }, healAfter);
        return;
    }
    openNerdVersion();
}

/* ---------- The void: how the page turns black ---------- */

// A line of light runs along the water of the header, from the logo outwards; the page opens there, up and down.
async function openVoid(stage, x, pageWidth, line, skipped, speed) {
    const half = (top, bottom) => cut({ polygon: [[0, top], [pageWidth, top], [pageWidth, bottom], [0, bottom]], left: 0, top, right: pageWidth, bottom }, copyOfPage(pageWidth), stage);
    const upper = half(0, line), lower = half(line, innerHeight);
    const light = element('div', 'light', stage);
    Object.assign(light.style, { top: `${line}px`, transformOrigin: `${x}px 50%` });
    // A hold plays the opening faster too.
    const animate = (target, frames, options) => {
        const running = target.animate(frames, options);
        running.playbackRate = speed();
        return running;
    };
    // Esc closes and removes the dialog mid-animation. Each wait ends at that close, in every engine, and a rejection
    // of an animation whose target is gone is caught, so none surfaces as an unhandled rejection.
    const gone = new Promise(resolve => stage.closest('dialog').addEventListener('close', resolve, { once: true }));
    const during = promise => Promise.race([promise, gone]).catch(() => {});
    await during(animate(light, [{ transform: 'scaleX(0)' }, { transform: 'scaleX(1)' }], { duration: 550, easing: 'ease-in', fill: 'both' }).finished);
    // A click during the light shows the rest at once: the opening does not start.
    if (skipped())
        return;
    const move = { duration: 1500, easing: 'cubic-bezier(0.7, 0, 0.8, 0.4)', fill: 'both' };
    animate(light, [{ opacity: 1 }, { opacity: 0 }], move);
    upper.classList.add('lit-below');
    lower.classList.add('lit-above');
    await during(Promise.all([
        animate(upper, [{ transform: 'none' }, { transform: `translateY(${-line - 40}px)` }], move).finished,
        animate(lower, [{ transform: 'none' }, { transform: `translateY(${innerHeight - line + 40}px)` }], move).finished,
    ]));
}

/* ---------- The page in ASCII ---------- */

// A line is a list of [text, class, link, term]. The page is a list of lines.
// The dashes and the middle dot become plain characters; the accents stay, as the page writes them.
const plainChar = ch => ch === '\u2013' || ch === '\u2014' ? '-' : ch === '\u00b7' ? '|' : ch;
const plain = text => [...text.replace(/\s+/g, ' ').trim()].map(plainChar).join('');

// The words of an element as the page shows them, without the popups that explain a term, and each
// term with the place its word stands at and the element it came from. The text is normalized as
// `plain` does, built character by character so the places stay exact.
function readTerms(found) {
    let text = '', space = false, open = null;
    const terms = [];
    const add = data => {
        for (const ch of data) {
            if (/\s/.test(ch)) {
                space = text.length > 0;
                continue;
            }
            if (space) {
                text += ' ';
                space = false;
            }
            if (open && open.start === undefined) {
                open.start = text.length;
            }
            text += plainChar(ch);
        }
    };
    const walk = node => {
        for (const child of node.childNodes) {
            if (child.nodeType === Node.TEXT_NODE) {
                add(child.data);
            } else if (child.nodeType === Node.ELEMENT_NODE && child.getAttribute('role') !== 'tooltip') {
                const button = child.classList.contains('term') ? child.querySelector('[role="button"]') : null;
                if (button) {
                    open = { source: child };
                    walk(button);
                    open.end = text.length;
                    terms.push(open);
                    open = null;
                } else {
                    walk(child);
                }
            }
        }
    };
    walk(found);
    return { text, terms };
}

const read = (parent, selector) => { const found = parent.querySelector(selector); return found ? readTerms(found) : { text: '', terms: [] }; };
const readAll = (parent, selector) => [...parent.querySelectorAll(selector)].map(found => readTerms(found).text);
const lengthOf = line => line.reduce((sum, [text]) => sum + text.length, 0);
const pad = (line, width) => [...line, [' '.repeat(Math.max(0, width - lengthOf(line))), '']];

// Wraps the text into lines of at most `width` columns, each with the place it starts at, so a
// term's word can be cut out of the line it stands in. The words of one term stay together, so a
// term never breaks over two lines and its overlay is one rectangle, as long as the term fits.
function wrap(text, width, terms) {
    const lines = [];
    let line = '', start = 0;
    const flush = () => { lines.push({ start, text: line }); line = ''; };
    // The words of the text; the words that start inside one term become one token, with the term's
    // own spaces and any punctuation that sticks to its last word.
    const tokens = [];
    for (const match of text.matchAll(/\S+/g)) {
        const end = match.index + match[0].length;
        const term = terms.find(t => match.index >= t.start && match.index < t.end) ?? null;
        const last = tokens.at(-1);
        if (term && last?.term === term) {
            last.end = end;
        } else {
            tokens.push({ at: match.index, end, term });
        }
    }
    for (const { at: wordAt, end } of tokens) {
        const word = text.slice(wordAt, end);
        if (line && line.length + 1 + word.length > width) {
            flush();
        }
        let rest = word, restAt = wordAt;
        while (rest.length > width) {
            lines.push({ start: restAt, text: rest.slice(0, width) });
            rest = rest.slice(width);
            restAt += width;
        }
        if (line) line += ' ';
        else start = restAt;
        line += rest;
    }
    if (line) flush();
    return lines;
}

// A paragraph's lines, each a list of pieces: [text, class, link, term]. A term's word is a piece
// of its own, so the drawing can mark it and show what it means.
const paragraph = ({ text, terms }, width, className = '') => {
    if (!text) return [];
    return wrap(text, width, terms).map(({ start, text: line }) => {
        const end = start + line.length, pieces = [];
        let cursor = start;
        for (const term of terms) {
            if (term.end <= start || term.start >= end) continue;
            const from = Math.max(term.start, start), to = Math.min(term.end, end);
            if (from > cursor) pieces.push([text.slice(cursor, from), className]);
            pieces.push([text.slice(from, to), className, undefined, term]);
            cursor = to;
        }
        if (cursor < end) pieces.push([text.slice(cursor, end), className]);
        return pieces;
    });
};

// Labels such as [C#] next to each other. A label is never split over two lines.
function labels(texts, width, className) {
    const lines = [[]];
    for (const text of texts) {
        if (lengthOf(lines.at(-1)) + text.length + 3 > width && lines.at(-1).length) {
            lines.push([]);
        }
        lines.at(-1).push([`[${text}]`, className], [' ', '']);
    }
    return texts.length ? lines : [];
}

// What is a link on the page is one here too: its texts carry the link they came from. A text that
// has a link already, such as the GitHub button of a box, keeps it.
const linked = (lines, source) => (source.href ? lines.map(line => line.map(([text, className, own, term]) => [text, className, own ?? source, term])) : lines);

// One link as a button.
const button = (link, label = plain(link.textContent)) => linked([[['[ ', 'threat'], [label, 'strong'], [' ]', 'threat']]], link)[0];

// The button of the GitHub link next to a card or row. That link is only an icon, so it has no text.
const repoButton = card => button(card.parentElement.querySelector('.repo'), 'GitHub');

// Links next to each other. Two empty lines between the rows keep them far enough apart for a finger.
function buttons(links, width) {
    const lines = [[]];
    for (const link of links) {
        const next = button(link);
        if (lengthOf(lines.at(-1)) + lengthOf(next) > width && lines.at(-1).length) {
            lines.push([], [], []);
        }
        lines.at(-1).push(...next, ['  ', '']);
    }
    return lines;
}

function box(title, arrow, lines, width, height) {
    const inner = width - 4, content = [...lines];
    while (content.length < height) {
        content.push([]);
    }
    // A name that leaves no room for the whole top edge gets a shorter one.
    const short = title.length + arrow.length + 9 > width;
    const [start, tail, end] = short ? ['+[ ', arrow.trim(), '+'] : ['+--[ ', arrow, '-+'];
    const dashes = '-'.repeat(Math.max(0, width - start.length - title.length - 2 - tail.length - end.length));
    return [
        [[start, 'edge'], [title, 'strong'], [` ]${dashes}`, 'edge'], [tail, 'threat'], [end, 'edge']],
        ...content.map(line => [['| ', 'edge'], ...pad(line, inner), [' |', 'edge']]),
        [[`+${'-'.repeat(width - 2)}+`, 'edge']],
    ];
}

const sideBySide = (blocks, widths, gap) => Array.from({ length: Math.max(...blocks.map(block => block.length)) },
    (_, r) => blocks.flatMap((block, b) => [...pad(block[r] ?? [], widths[b]), [b < blocks.length - 1 ? ' '.repeat(gap) : '', '']]));

function logoLines({ letters, signature }) {
    const over = signature.split('\n').slice(1), rows = letters.split('\n').slice(1);
    return rows.map((row, r) => {
        const line = [], warm = `warm${Math.floor(r / rows.length * 3) + 1}`;
        for (let c = 0; c < Math.max(row.length, over[r].length); c++) {
            const top = over[r][c] ?? ' ', className = top === ' ' ? warm : 'strong', letter = top === ' ' ? row[c] ?? ' ' : top;
            if (line.at(-1)?.[1] === className) {
                line.at(-1)[0] += letter;
            } else {
                line.push([letter, className]);
            }
        }
        return line;
    });
}

function headerLines(cols) {
    // The wide logo (46), the gap (2) and the wide name (54) need 102 columns.
    const home = document.querySelector('.home'), wide = cols >= 102;
    const set = wide ? art.wide : art.narrow, logo = logoLines(set);
    const text = [
        ...set.name.split('\n').slice(1).map(line => [[line, 'strong']]),
        [], [[read(home, '.role').text, '']],
        // Without the language button: the nerd version's header shows the links to other sites.
        [], ...buttons(home.querySelectorAll('.links a:not(.language)'), 34),
    ];
    if (!wide) {
        return [...logo, [], ...text];
    }
    const above = Math.floor((logo.length - text.length) / 2);
    return sideBySide([logo, [...Array(above).fill([]), ...text]], [46, cols - 48], 2);
}

const sectionLines = {
    '.lead'([lead], cols) {
        return [...paragraph(readTerms(lead), Math.min(cols, 80)), []];
    },
    '.app'(apps, cols) {
        // At most three boxes next to each other, as on the page: with more, a box gets too narrow to read.
        // From 100 columns a box has the 32 characters that the longest name needs.
        const side = cols >= 100, width= side ? Math.floor((cols - 4) / 3) : cols;
        const content = apps.map(app => paragraph(read(app, 'p'), width - 4));
        const height = side ? Math.max(...content.map(lines => lines.length)) : 0;
        const boxes = apps.map((app, i) => {
            const drawn = box(read(app, 'h3').text, app.href ? ' -> ' : '', content[i], width, height);
            // The GitHub button stands in the bottom edge, at the right, as the name stands in the top edge.
            const repo = repoButton(app);
            drawn[drawn.length - 1] = [[`+${'-'.repeat(width - 3 - lengthOf(repo))}`, 'edge'], ...repo, ['-+', 'edge']];
            return linked(drawn, app);
        });
        // Boxes below each other get an empty line between them: a button is higher than its line.
        const threes = Array.from({ length: Math.ceil(boxes.length / 3) }, (_, i) => boxes.slice(3 * i, 3 * i + 3));
        const rows = side ? threes.map(row => sideBySide(row, row.map(() => width), 2)) : boxes;
        return rows.flatMap((lines, i) => (i ? [[], ...lines] : lines));
    },
    '.timeline > li'(entries, cols) {
        return entries.flatMap((entry, i) => {
            const side = cols >= 70, width = side ? cols - 15 : cols, period = [read(entry, '.period').text, i ? 'soft' : 'warm1'];
            const text = [
                ...paragraph(read(entry, 'h3'), width, 'strong'), ...paragraph(read(entry, '.at'), width, 'soft'),
                ...paragraph(read(entry, '.at + p'), width), ...labels(readAll(entry, '.skills li'), width, 'warm1'),
            ];
            return [...(i ? [[['-'.repeat(cols), 'edge']]] : []), ...(side ? sideBySide([[[period]], text], [13, width], 2) : [[period], ...text])];
        });
    },
    '.row'(rows, cols) {
        return rows.flatMap((row, i) => {
            // A row with a repo gets its button on a line of its own.
            const repo = row.parentElement.querySelector('.repo') ? [[], repoButton(row)] : [];
            const body = [...paragraph(read(row, '.body > span'), cols - 2), ...labels(readAll(row, '.foot > span'), cols - 2, 'warm1'), ...repo];
            // The words of the title that open the repo are a link of their own, over the row's link.
            // Their source is the hidden .words link next to the row; a row without one keeps its title whole.
            const words = row.parentElement.querySelector('.words');
            const split = words ? line => line.flatMap(([text, ...rest]) => {
                const at = text.indexOf(words.textContent);
                return at < 0 ? [[text, ...rest]] : [[text.slice(0, at), ...rest], [words.textContent, 'warm1', words], [text.slice(at + words.textContent.length), ...rest]];
            }) : line => line;
            // A long title goes on over the next line, so it stays within the columns.
            const [title, ...more] = paragraph(read(row, 'strong'), cols - 4, 'strong').map(split);
            return [...(i ? [[]] : []), ...linked([
                [...pad([['* ', 'threat'], ...title], cols - 2), [row.href ? '->' : '', 'threat']],
                ...more.map(line => [['  ', ''], ...line]),
                ...body.map(line => [['  ', ''], ...line]),
            ], row)];
        });
    },
    '.contact'([contact], cols) {
        return [...paragraph(read(contact, '.area'), cols), [], ...buttons(contact.querySelectorAll('.links a'), cols)];
    },
};

function pageLines(cols) {
    const lines = [
        ...headerLines(cols), [],
        [['='.repeat(cols), 'threat']], [['-'.repeat(cols), 'threat']], [['- '.repeat(cols / 2), 'threat']], [],
        ...[...document.querySelectorAll('main .intro p')].flatMap(p => [...paragraph(readTerms(p), Math.min(cols, 80)), []]),
    ];
    for (const section of document.querySelectorAll('main section')) {
        const title = read(section, 'h2').text;
        lines.push([], [['==[ ', 'threat'], [title, 'strong'], [` ]${'='.repeat(cols - title.length - 6)}`, 'threat']], []);
        for (const [selector, draw] of Object.entries(sectionLines)) {
            const found = [...section.querySelectorAll(selector)];
            if (found.length) {
                lines.push(...draw(found, cols));
            }
        }
    }
    // Two empty lines between the last line of Contact and the cursor.
    lines.push([], []);
    return lines;
}

/* ---------- The show ---------- */

function openNerdVersion() {
    const dialog = element('dialog', 'nerd', document.body);
    dialog.setAttribute('aria-label', dutch ? 'Nerdversie van deze pagina' : 'Nerd version of this page');
    dialog.tabIndex = -1;
    const close = element('button', 'close', dialog);
    close.type = 'button';
    close.setAttribute('aria-label', dutch ? '/exit, sluit de nerdversie' : '/exit, close the nerd version');
    element('span', 'prompt', close, '>').setAttribute('aria-hidden', 'true');
    close.append('/exit');
    const said = element('p', 'said', dialog);
    said.setAttribute('role', 'status');
    const stage = element('div', 'stage', dialog);
    stage.setAttribute('aria-hidden', 'true');
    // The page is inert behind the dialog, so the links here need their own copy of its new-tab hint.
    const newTab = element('p', '', dialog, document.getElementById('new-tab').textContent);
    newTab.id = 'nerd-new-tab';
    newTab.hidden = true;

    const { left, width } = brand.getBoundingClientRect(), middle = left + width / 2;
    // Before the lock below removes the page's scrollbar: the copies must keep the page's width,
    // and the cut line its place, so the void opens where the copies draw the water.
    const pageWidth = document.documentElement.clientWidth;
    const line = document.querySelector('.water').getBoundingClientRect().top;
    let closed = false, hurry = false, done = false, rate = 1;
    let wake = () => {}, waitTimer = null, waitEnd = 0;
    const release = () => {
        clearTimeout(waitTimer);
        waitTimer = null;
        wake();
    };
    // One timer for a wait and for a rate change: it ends at waitEnd, in real time.
    const startTimer = time => {
        waitEnd = performance.now() + time / rate;
        waitTimer = setTimeout(release, time / rate);
    };
    // Waits, but not after a short press: that shows the rest at once.
    const wait = time => {
        if (hurry || closed)
            return null;
        return new Promise(go => {
            wake = go;
            startTimer(time);
        });
    };
    // A hold plays everything faster; a running wait keeps its remaining show time over the new rate.
    const setRate = next => {
        if (next === rate)
            return;
        const remaining = waitTimer ? Math.max(0, (waitEnd - performance.now()) * rate) : 0;
        rate = next;
        if (waitTimer) {
            clearTimeout(waitTimer);
            startTimer(remaining);
        }
        for (const running of stage.getAnimations({ subtree: true })) {
            running.playbackRate = rate;
        }
    };
    const skip = () => {
        hurry = true;
        release();
        for (const running of stage.getAnimations({ subtree: true })) {
            if (running.effect.getTiming().iterations !== Infinity) {
                running.finish();
            }
        }
    };

    // Once all is drawn, the same press stops the pulse of the red glow, or starts it again.
    const press = () => {
        if (done) {
            dialog.classList.toggle('still');
        } else {
            skip();
        }
    };

    // A hold of 300 ms speeds the show up; a shorter press skips, as a click always did.
    let holdTimer = null, holding = false, heldClick = false, keyHeld = false;
    const beginHold = () => {
        // Once all is drawn a hold has nothing to speed up; the press stops the pulse instead.
        if (done)
            return;
        clearTimeout(holdTimer);
        holdTimer = setTimeout(() => {
            holding = true;
            // The drawing can end during the wait; draw() has then set the rate back to 1.
            if (!done)
                setRate(holdRate);
        }, holdMs);
    };
    const endHold = () => {
        clearTimeout(holdTimer);
        holdTimer = null;
        if (holding) {
            holding = false;
            if (!done) {
                setRate(1);
            }
        }
    };
    const onPointerEnd = () => {
        const wasHolding = holding;
        endHold();
        // The click that follows a hold must not skip or stop the pulse.
        if (wasHolding) {
            heldClick = true;
        }
    };
    addEventListener('pointerup', onPointerEnd);
    addEventListener('pointercancel', endHold);
    addEventListener('blur', endHold);
    dialog.addEventListener('pointerdown', event => {
        heldClick = false;
        if (event.button !== 0 || event.target.closest('a, .close, .term'))
            return;
        beginHold();
    });
    // A long press must not open the context menu; the style sheet also forbids selecting text.
    dialog.addEventListener('contextmenu', event => {
        if (holding) {
            event.preventDefault();
        }
    });
    dialog.addEventListener('click', event => {
        if (event.target.closest('.close')) {
            dialog.close();
            return;
        }
        if (heldClick) {
            heldClick = false;
            return;
        }
        if (!event.target.closest('a, .term')) {
            press();
        }
    });
    dialog.addEventListener('keydown', event => {
        // Escape closes an open explanation first, as on the page (menu.js); a second Escape leaves.
        if (event.key === 'Escape' && dialog.querySelector('.term:is(:hover, :focus-within):not(.closed)')) {
            event.preventDefault();
            return;
        }
        // The space bar scrolls once all is drawn and no key is held; a repeat is the key held down, not a new press.
        if (event.target !== dialog || !(event.key === 'Enter' || (event.key === ' ' && (!done || keyHeld))))
            return;
        event.preventDefault();
        if (event.repeat)
            return;
        keyHeld = true;
        beginHold();
    });
    dialog.addEventListener('keyup', event => {
        if (!keyHeld || !(event.key === 'Enter' || event.key === ' '))
            return;
        keyHeld = false;
        if (holding) {
            endHold();
        } else {
            clearTimeout(holdTimer);
            holdTimer = null;
            press();
        }
    });
    dialog.addEventListener('close', () => {
        closed = true;
        release();
        endHold();
        removeEventListener('pointerup', onPointerEnd);
        removeEventListener('pointercancel', endHold);
        removeEventListener('blur', endHold);
        removeEventListener('resize', dialog.redraw);
        document.documentElement.classList.remove('locked');
        dialog.remove();
        healLogo();
    });

    async function show() {
        const opening = calm.matches ? null : openVoid(stage, middle, pageWidth, line, () => hurry || closed, () => rate);
        // The void has made its copies of the broken page by now. The page behind it is made whole
        // at once, as the ASCII page reads its texts from it.
        healDamage();
        await opening;
        if (closed)
            return;
        stage.replaceChildren();

        const sentence = element('p', 'sentence', stage);
        const first = element('span', 'first', sentence), second = element('span', 'second', sentence);
        const cursor = element('span', 'cursor', first);
        const type = async (text, pause) => {
            for (const letter of text) {
                cursor.before(letter);
                await wait(pause);
            }
        };
        if (calm.matches) {
            // Both sentences stand at once, then the whole page.
            cursor.before(sentences.first.join(''));
            second.append(sentences.second, cursor);
            await wait(4000);
        } else {
            await wait(thinkTime);
            cursor.classList.add('steady');
            await type(sentences.first[0], 75);
            await type(sentences.first[1], 420);
            cursor.classList.remove('steady');
            await wait(1100);
            cursor.classList.add('steady');
            await type(sentences.first[2], 65);
            cursor.classList.remove('steady');
            // The second sentence is a line of its own, in the red with glow.
            second.append(cursor);
            cursor.classList.add('steady');
            await type(sentences.second, 65);
            cursor.classList.remove('steady');
            await wait(1200);
        }
        if (closed)
            return;
        hurry = calm.matches;
        await draw();
    }

    async function draw() {
        const screen = element('pre', 'screen', null), cursor = element('span', 'cursor steady', screen);
        stage.replaceChildren(screen);
        const fit = () => {
            // Below 34 characters the logo does not fit, so there the letters get smaller.
            const { paddingLeft, paddingRight } = getComputedStyle(screen);
            const cols = Math.min(104, Math.floor((screen.clientWidth - parseFloat(paddingLeft) - parseFloat(paddingRight)) / letterWidth(screen)));
            // In rem, not em: the style sheet sets the screen at 0.9375rem, and em would count from the parent.
            screen.style.fontSize = cols < 34 ? `${0.9375 * cols / 34}rem` : '';
            // Whole pixels: browsers round a line of 14.4 px their own way, and the links then shift down the page.
            // At least 16 px: a link box is 44 px tall. Rows of buttons stand three lines apart, and a GitHub
            // button two lines above the next box or row, so a smaller line height lets them overlap.
            screen.style.lineHeight = `${Math.max(16, Math.round(parseFloat(getComputedStyle(screen).fontSize) * 1.2))}px`;
            return Math.max(34, cols);
        };
        let cols = fit(), lines = pageLines(cols);
        const add = (text, className) => { const span = element('span', className, null, text); cursor.before(span); return span; };
        let row = 0, budget = 0, speed = 14, last = 0;
        // The boxes stand next to each other in the same lines, so a link or term lies over its part of the drawing.
        const layer = element('div', 'links-over', dialog);
        // One overlay per link or term of the page, kept across redraws, so a resize does not throw the focus away.
        const linkElements = new Map(), termElements = new Map();
        // Tab follows the order of the page: an overlay goes in before the first one whose source stands
        // after its own. No overlay moves, so the focus stays.
        const insertInPageOrder = (made, source) => layer.insertBefore(made, [...layer.children].find(other => source.compareDocumentPosition(other.source) & Node.DOCUMENT_POSITION_FOLLOWING) ?? null);
        const placeOverlays = () => {
            const areas = new Map(), termAreas = new Map(), letter = letterWidth(screen), style = getComputedStyle(screen), high = parseFloat(style.lineHeight);
            // Only the rows drawn so far: a link or term never lies over text that is not there yet.
            lines.slice(0, row).forEach((line, lineRow) => {
                let col = 0;
                for (const [text, , source, term] of line) {
                    if (source) {
                        const area = areas.get(source) ?? { left: col, right: 0, top: lineRow };
                        areas.set(source, { left: Math.min(area.left, col), right: Math.max(area.right, col + text.length), top: area.top, bottom: lineRow + 1 });
                    }
                    if (term) {
                        const area = termAreas.get(term.source) ?? { left: col, right: 0, top: lineRow };
                        termAreas.set(term.source, { left: Math.min(area.left, col), right: Math.max(area.right, col + text.length), top: area.top, bottom: lineRow + 1 });
                    }
                    col += text.length;
                }
            });
            for (const [source, { left, right, top, bottom }] of areas) {
                let link = linkElements.get(source);
                if (!link) {
                    link = element('a', 'link', null);
                    link.source = source;
                    // A GitHub button is drawn after the boxes next to its own, so its link goes in before theirs.
                    insertInPageOrder(link, source);
                    link.href = source.href;
                    link.rel = source.rel;
                    // As on the page: a link to another site opens a new tab and says so.
                    if (source.target) {
                        link.target = source.target;
                        link.setAttribute('aria-describedby', newTab.id);
                    }
                    // A box or row is named by its title. The GitHub icon has no text: its name is its aria-label.
                    link.setAttribute('aria-label', source.getAttribute('aria-label') ?? (source.querySelector('h3, strong') ?? source).textContent.trim());
                    linkElements.set(source, link);
                }
                const height = Math.max(44, (bottom - top) * high);
                Object.assign(link.style, {
                    left: `${screen.offsetLeft + parseFloat(style.paddingLeft) + left * letter}px`,
                    top: `${screen.offsetTop + parseFloat(style.paddingTop) + (top + bottom) / 2 * high - height / 2}px`,
                    width: `${(right - left) * letter}px`,
                    height: `${height}px`,
                });
            }
            // A term lies over its word, with the same dotted line as on the page; its popup stands
            // below the word, as wide as the drawing allows and never past its edge.
            const padLeft = parseFloat(style.paddingLeft), padRight = parseFloat(style.paddingRight);
            const screenLeft = screen.offsetLeft + padLeft, inner = screen.clientWidth - padLeft - padRight;
            for (const [source, { left, right, top, bottom }] of termAreas) {
                let holder = termElements.get(source), popup = holder?.querySelector('[role="tooltip"]');
                if (!holder) {
                    // The page's own markup, so a change to it is made in one place. The popup gets an
                    // id of its own: the page's id stands once already.
                    holder = source.cloneNode(true);
                    holder.source = source;
                    popup = holder.querySelector('[role="tooltip"]');
                    popup.id = 'nerd-' + popup.id;
                    holder.querySelector('[role="button"]').setAttribute('aria-describedby', popup.id);
                    insertInPageOrder(holder, source);
                    termElements.set(source, holder);
                }
                const leftPx = screenLeft + left * letter;
                Object.assign(holder.style, {
                    left: `${leftPx}px`,
                    top: `${screen.offsetTop + parseFloat(style.paddingTop) + top * high}px`,
                    width: `${(right - left) * letter}px`,
                    height: `${(bottom - top) * high}px`,
                });
                const popupWidth = Math.min(46 * letter, inner);
                popup.style.left = `${Math.min(Math.max(leftPx, screenLeft), screenLeft + inner - popupWidth) - leftPx}px`;
                popup.style.width = `${popupWidth}px`;
            }
        };
        // A resize redraws only when the number of columns changed, and always places the links and terms.
        dialog.redraw = () => {
            screen.style.fontSize = '';
            const now = fit();
            if (now !== cols) {
                cols = now;
                lines = pageLines(cols);
                screen.replaceChildren(cursor);
                for (const line of lines) {
                    for (const [text, className] of line) {
                        if (text) {
                            add(text, className);
                        }
                    }
                    add('\n', '');
                }
                // The whole drawing stands now, also when a resize interrupted it.
                row = lines.length;
            }
            placeOverlays();
        };
        addEventListener('resize', dialog.redraw);
        // The logo and the name take about 1.6 seconds, the rest goes faster and faster.
        while (row < lines.length && !closed) {
            if (hurry) {
                budget = Infinity;
            }
            for (; row < lines.length && budget > 0; row++) {
                for (const [text, className] of lines[row]) {
                    if (text) {
                        add(text, className);
                    }
                    budget -= text.length;
                }
                add('\n', '');
            }
            if (row < lines.length) {
                // The speed counts per second, not per frame: a 120 Hz screen draws at the same speed.
                const now = await new Promise(requestAnimationFrame), factor = (last ? (now - last) / (1000 / 60) : 1) * rate;
                last = now;
                speed = Math.min(60, speed + 0.12 * factor);
                budget += speed * factor;
            }
        }
        // Blinks a few times and then stands still: nothing keeps moving next to text.
        cursor.className = 'cursor last';
        // A hold that is still down has nothing left to speed up: the glow returns to normal speed.
        setRate(1);
        done = true;
        if (closed)
            return;
        dialog.redraw();
    }

    document.documentElement.classList.add('locked');
    dialog.showModal();
    // Not on /exit: Enter and the space bar then skip or speed up the show, and the arrow keys scroll.
    dialog.focus();
    // A screen reader announces a status only when its text changes after the region exists,
    // so the sentence goes in a moment after the dialog opens, not in the same step.
    setTimeout(() => { said.textContent = sentences.first.join('') + ' ' + sentences.second; }, 250);
    show();
}

// A press on the top bar while a list of the bar is open only closes the list. It is read at
// the press: by the click the browser has closed the list.
let closingList = false;
bar.addEventListener('pointerdown', () => {
    closingList = Boolean(bar.querySelector('.menu:popover-open'));
});

// The whole top bar counts as a tap; the links in it, and the nav with its list, keep their own action.
bar.addEventListener('click', event => {
    // A click from the keyboard has no detail, and never closes the list.
    const closing = closingList && event.detail > 0;
    closingList = false;
    if (closing || event.target.closest('a:not(.top), .nav'))
        return;
    hit(event);
});

// The logo and the name, drawn in two sizes.
const art = {
    wide: {
        letters: `
       @@@@@@_                _@@@@@@
      @@@@@@@@@@_          _@@@@@@@@@@
     u@@@@@@@@@@@@@_    _@@@@@@@@@@@@@_
    _@@@@@% *@@@@@@@@__@@@@@@@@" %@@@@@
    @@@@@@    "%@@@@@@@@@@@@*     @@@@@@
   @@@@@@        "@@@@@@@@"       "@@@@@y
  _@@@@@%           "*M*           M@@@@@_
 _@@@@@%                               *@@
 @@@@*                                   %@
 """                                      "



 ____,                               ______
 %@@@                               _@@@@@%
  @@@@                              @@@@@@
  "@@@@@y             @@_          @@@@@@
   "@@@@@_      _,@@@@@@@@_       _@@@@@'
    %@@@@@    ,@@@@@@@@@@@@@@_    @@@@@%
     @@@@@@_@@@@@@@@r  n@@@@@@@@_@@@@@@
     "@@@@@@@@@@@@"      *@@@@@@@@@@@@
      u@@@@@@@@r            n@@@@@@@@~
       %MMMMM"                "MMMMM*`,
        signature: `






                 ___
          _@@@@@@@@@@@@@_     ___@@@@__
      _@@@@@*"" _y      ]@@@@@@@@@MM**M@_
    _@@M"     @@"     _@@@@@*"     _,@@@"
   @@" _@* _@@*   _@@@@@@"        '''
   "M@M"  @@@_@@@@@*" %@@@______
        _@@""@@@_        '""""""@@
       @@%    "@@@           _@@@M
      @@"       %@@@   __@@@@@@*
      "         *@@@@@@@@@M*"






`,
        name: `
@@@@@    @@@@   @@@@@@  @@
@@  @@  @@  @@  @@      @@
@@@@@   @@  @@  @@@@@   @@
@@ @@   @@  @@  @@      @@
@@  @@   @@@@   @@@@@@  @@@@@@

 @@@@@  @@@@@@  @@@@@@  @@  @@  @@@@@@  @@  @@   @@@@@
@@        @@    @@      @@  @@  @@      @@@ @@  @@
 @@@@     @@    @@@@@   @@  @@  @@@@@   @@@@@@   @@@@
    @@    @@    @@       @@@@   @@      @@ @@@      @@
@@@@@     @@    @@@@@@    @@    @@@@@@  @@  @@  @@@@@`,
    },
    narrow: {
        letters: `
     @@@@@_          _@@@@@_
    @@@@@@@@@_     @@@@@@@@@
   u@@@@"%@@@@@@_@@@@@@*M@@@@
  _@@@@    "@@@@@@@@M'   %@@@@
  @@@@%      '%@@@"       @@@@_
 @@@@%                       %@
u@@M                          ML



'@@@                       @@@@@
 M@@                      _@@@@
  %@@@W       u@@@=       @@@@
   @@@@_  _@@@@@@@@@@_   @@@@M
    @@@@_@@@@@@  n@@@@@@@@@@r
    """""""""      """""""""
     %@@@M"           *@@@@'`,
        signature: `





       _@@@@@@@@@@_   __,@@__
    @@@M*" _@    _@@@@@M*"""@@
  u@*_,r @@"  _@@@@"     r**"
  "MM" @@@@@@@*"*@@@____
     _@@ "@@_          _@
    u@"    "@@_   __@@@M"
    "'      %@@@@@@M"'




`,
        name: `
@@@   @@  @@@@ @
@  @ @  @ @    @
@@@  @  @ @@@  @
@ @  @  @ @    @
@  @  @@  @@@@ @@@@

 @@@ @@@ @@@@ @  @ @@@@ @  @  @@@
@     @  @    @  @ @    @@ @ @
 @@   @  @@@  @  @ @@@  @ @@  @@
   @  @  @    @  @ @    @  @    @
@@@   @  @@@@  @@  @@@@ @  @ @@@`,
    },
};
