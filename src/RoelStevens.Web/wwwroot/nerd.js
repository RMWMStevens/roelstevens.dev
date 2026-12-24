// The nerd version of the home page, behind three taps on the top bar.
// The script reads its texts from the page, so they are only in Profile.cs.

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

const calm = matchMedia('(prefers-reduced-motion: reduce)');
const brand = document.querySelector('.home .brand');
const bar = document.querySelector('header.band');
const random = (low, high) => low + Math.random() * (high - low);

function element(tag, className, parent, text = '') {
    const made = document.createElement(tag);
    made.className = className;
    made.textContent = text;
    parent?.append(made);
    return made;
}

/* ---------- Breaking the logo into pieces, and cutting the page in two ---------- */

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

// A copy of what is on the screen now, for one piece of the page.
function copyOfPage(pageWidth) {
    const copy = element('div', 'copy', null);
    // Tab and screen readers skip the copies: they only show what the void moves (WCAG 4.1.2).
    copy.inert = true;
    copy.style.width = `${pageWidth}px`;
    for (const part of document.querySelectorAll('body > header, body > main')) {
        const twin = part.cloneNode(true);
        // What starts below the screen is not in the picture.
        [...part.children].forEach((child, i) => {
            if (child.getBoundingClientRect().top > innerHeight) {
                twin.children[i].hidden = true;
            }
        });
        twin.removeAttribute('id');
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
    healGlitches();
}

/* ---------- The glitches: words in the nerd mono font, and --- over the water ---------- */

// Each parent whose text a glitch split keeps its original child nodes and their text,
// so healing puts the exact HTML back.
const glitchSaved = new Map();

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
                if (parent.closest('.glitch, button, .water, script, style'))
                    return NodeFilter.FILTER_REJECT;
                // Only what is rendered; the word check below sees the first screen, where a tap scrolls to.
                if (!parent.getClientRects().length)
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
function pickWords(wanted) {
    const candidates = glitchCandidates();
    for (let i = candidates.length - 1; i > 0; i--) {
        const j = Math.floor(Math.random() * (i + 1));
        [candidates[i], candidates[j]] = [candidates[j], candidates[i]];
    }
    const first = [candidates.find(c => c.inHeader), candidates.find(c => !c.inHeader)].filter(Boolean);
    return [...first, ...candidates.filter(c => !first.includes(c))].slice(0, wanted);
}

// Wraps one word in a .glitch span and compensates its width, so nothing on the page moves.
function glitchWord({ node, start, end, word }) {
    const parent = node.parentElement;
    if (!glitchSaved.has(parent)) {
        glitchSaved.set(parent, [...parent.childNodes].map(child => ({ node: child, data: child.nodeType === Node.TEXT_NODE ? child.data : null })));
    }
    const range = document.createRange();
    range.setStart(node, start);
    range.setEnd(node, end);
    const width = range.getBoundingClientRect().width;
    node.splitText(end);
    const held = node.splitText(start);
    const span = element('span', 'glitch', null, word);
    held.replaceWith(span);
    // The mono font must keep the word's width (measured: at most 0.03 px off). A zero line height
    // keeps its taller metrics from growing the line box; the block's own strut keeps the line whole.
    span.style.letterSpacing = `${(width - span.getBoundingClientRect().width) / word.length}px`;
    span.style.lineHeight = '0';
}

function applyGlitches(wanted) {
    // Group the picks by text node and cut the last word first, so the offsets stay valid.
    const byNode = new Map();
    for (const pick of pickWords(wanted)) {
        if (!byNode.has(pick.node)) {
            byNode.set(pick.node, []);
        }
        byNode.get(pick.node).push(pick);
    }
    for (const words of byNode.values()) {
        words.sort((a, b) => b.start - a.start);
        for (const word of words) {
            glitchWord(word);
        }
    }
}

// Lays --- over the water line, in places spread over its width.
function glitchWater(total) {
    const water = document.querySelector('.water');
    const dashes = [...water.querySelectorAll('.dash')];
    for (let i = dashes.length; i < total; i++) {
        let left = random(2, 90);
        for (let tries = 0; tries < 10 && dashes.some(other => Math.abs(parseFloat(other.style.left) - left) < 8); tries++) {
            left = random(2, 90);
        }
        const dash = element('span', 'dash', water, '---');
        dash.style.left = `${left}%`;
        // At 200% text a --- reaches past the end of the line; move it back inside.
        const box = water.getBoundingClientRect();
        const overflow = dash.getBoundingClientRect().right - box.right;
        if (overflow > 0)
            dash.style.left = `${left - overflow / box.width * 100}%`;
        dashes.push(dash);
    }
}

function healGlitches() {
    for (const [parent, saved] of glitchSaved) {
        for (const { node, data } of saved) {
            if (data !== null) {
                node.data = data;
            }
        }
        parent.replaceChildren(...saved.map(({ node }) => node));
    }
    glitchSaved.clear();
    for (const dash of document.querySelector('.water').querySelectorAll('.dash')) {
        dash.remove();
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
    if (clicks === 1) {
        breakLogo();
    }
    if (clicks < clicksToBreak) {
        // The first two taps also break words and the water line; the second tap adds more.
        const have = clicks === 1 ? 0 : document.querySelectorAll('.glitch').length;
        const wanted = clicks === 1 ? Math.floor(random(4, 7)) : Math.floor(random(10, 15));
        applyGlitches(wanted - have);
        glitchWater(clicks === 1 ? 2 : 5);
        moveShards(clicks);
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

// A line is a list of [text, class, link]. The page is a list of lines.
const plain = text => text.replace(/\s+/g, ' ').trim().replace(/[\u2013\u2014]/g, '-').replace(/\u00b7/g, '|');
const read = (parent, selector) => plain(parent.querySelector(selector)?.textContent ?? '');
const readAll = (parent, selector) => [...parent.querySelectorAll(selector)].map(found => plain(found.textContent));
const lengthOf = line => line.reduce((sum, [text]) => sum + text.length, 0);
const pad = (line, width) => [...line, [' '.repeat(Math.max(0, width - lengthOf(line))), '']];

function wrap(text, width) {
    const lines = [''];
    for (let word of text.split(' ')) {
        if (lines.at(-1) && lines.at(-1).length + 1 + word.length > width) {
            lines.push('');
        }
        while (word.length > width) {
            lines[lines.length - 1] = word.slice(0, width);
            word = word.slice(width);
            lines.push('');
        }
        lines[lines.length - 1] += (lines.at(-1) ? ' ' : '') + word;
    }
    return lines;
}

const paragraph = (text, width, className = '') => (text ? wrap(text, width).map(line => [[line, className]]) : []);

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

// What is a link on the page is one here too: its texts carry the link they came from.
const linked = (lines, source) => (source.href ? lines.map(line => line.map(([text, className]) => [text, className, source])) : lines);

// Links next to each other. Two empty lines between the rows keep them far enough apart for a finger.
function buttons(links, width) {
    const lines = [[]];
    for (const link of links) {
        const label = plain(link.textContent);
        if (lengthOf(lines.at(-1)) + label.length + 4 > width && lines.at(-1).length) {
            lines.push([], [], []);
        }
        lines.at(-1).push(...linked([[['[ ', 'threat'], [label, 'strong'], [' ]', 'threat']]], link)[0], ['  ', '']);
    }
    return lines;
}

function box(title, arrow, lines, width, height) {
    const inner = width - 4, content = [...lines];
    while (content.length < height) {
        content.push([]);
    }
    return [
        [['+--[ ', 'edge'], [title, 'strong'], [` ]${'-'.repeat(Math.max(0, width - title.length - arrow.length - 9))}`, 'edge'], [arrow, 'threat'], ['-+', 'edge']],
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
    const home = document.querySelector('.home'), wide = cols >= 100;
    const set = wide ? art.wide : art.narrow, logo = logoLines(set);
    const text = [
        ...set.name.split('\n').slice(1).map(line => [[line, 'strong']]),
        [], [[read(home, '.role'), '']],
        [], ...buttons(home.querySelectorAll('.links a'), 34),
    ];
    if (!wide) {
        return [...logo, [], ...text];
    }
    const above = Math.floor((logo.length - text.length) / 2);
    return sideBySide([logo, [...Array(above).fill([]), ...text]], [46, cols - 48], 2);
}

const sectionLines = {
    '.app'(apps, cols) {
        const side = cols >= 90, width = side ? Math.floor((cols - 2 * (apps.length - 1)) / apps.length) : cols;
        const content = apps.map(app => [...paragraph(read(app, '.status'), width - 4, 'soft'), ...paragraph(read(app, 'p'), width - 4)]);
        const height = side ? Math.max(...content.map(lines => lines.length)) : 0;
        const boxes = apps.map((app, i) => linked(box(read(app, 'h3'), app.href ? ' -> ' : '', content[i], width, height), app));
        return side ? sideBySide(boxes, boxes.map(() => width), 2) : boxes.flat();
    },
    '.timeline > li'(entries, cols) {
        return entries.flatMap((entry, i) => {
            const side = cols >= 70, width = side ? cols - 15 : cols, period = [read(entry, '.period'), i ? 'soft' : 'warm1'];
            const text = [
                ...paragraph(read(entry, 'h3'), width, 'strong'), ...paragraph(read(entry, '.at'), width, 'soft'),
                ...paragraph(read(entry, '.at + p'), width), ...labels(readAll(entry, '.skills li'), width, 'warm1'),
            ];
            return [...(i ? [[['-'.repeat(cols), 'edge']]] : []), ...(side ? sideBySide([[[period]], text], [13, width], 2) : [[period], ...text])];
        });
    },
    '.row'(rows, cols) {
        return rows.flatMap((row, i) => [...(i ? [[]] : []), ...linked([
            [...pad([['* ', 'threat'], [read(row, 'strong'), 'strong']], cols - 2), [row.href ? '->' : '', 'threat']],
            ...[...paragraph(read(row, '.body > span'), cols - 2), ...paragraph(read(row, '.foot'), cols - 2, 'soft')].map(line => [['  ', ''], ...line]),
        ], row)]);
    },
    '.contact'([contact], cols) {
        return [...paragraph(read(contact, '.area'), cols), [], ...buttons(contact.querySelectorAll('.links a'), cols)];
    },
};

function pageLines(cols) {
    const lines = [
        ...headerLines(cols), [],
        [['='.repeat(cols), 'threat']], [['-'.repeat(cols), 'threat']], [['- '.repeat(cols / 2), 'threat']], [],
        ...[...document.querySelectorAll('main .intro p')].flatMap(p => [...paragraph(plain(p.textContent), Math.min(cols, 80)), []]),
    ];
    for (const section of document.querySelectorAll('main section')) {
        const title = read(section, 'h2').toUpperCase();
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
    dialog.setAttribute('aria-label', 'Nerd version of this page');
    dialog.tabIndex = -1;
    const close = element('button', 'close', dialog);
    close.type = 'button';
    close.setAttribute('aria-label', '/exit, close the nerd version');
    element('span', 'prompt', close, '>').setAttribute('aria-hidden', 'true');
    close.append('/exit');
    const said = element('p', 'said', dialog);
    said.setAttribute('role', 'status');
    const stage = element('div', 'stage', dialog);
    stage.setAttribute('aria-hidden', 'true');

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
        if (event.button !== 0 || event.target.closest('a, .close'))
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
        if (!event.target.closest('a')) {
            press();
        }
    });
    dialog.addEventListener('keydown', event => {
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
        if (!calm.matches) {
            await openVoid(stage, middle, pageWidth, line, () => hurry || closed, () => rate);
        }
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
            cursor.before('Congratulations... You figured it out!');
            second.append('What did I tell you?!', cursor);
            await wait(4000);
        } else {
            await wait(thinkTime);
            cursor.classList.add('steady');
            await type('Congratulations', 75);
            await type('...', 420);
            cursor.classList.remove('steady');
            await wait(1100);
            cursor.classList.add('steady');
            await type(' You figured it out!', 65);
            cursor.classList.remove('steady');
            // The second sentence is a line of its own, in the red with glow.
            second.append(cursor);
            cursor.classList.add('steady');
            await type('What did I tell you?!', 65);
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
        const letterWidth = () => {
            const probe = element('span', '', screen, '0'.repeat(50)), { width } = probe.getBoundingClientRect();
            probe.remove();
            return width / 50;
        };
        const fit = () => {
            // Below 34 characters the logo does not fit, so there the letters get smaller.
            const { paddingLeft, paddingRight } = getComputedStyle(screen);
            const cols = Math.min(104, Math.floor((screen.clientWidth - parseFloat(paddingLeft) - parseFloat(paddingRight)) / letterWidth()));
            // In rem, not em: the style sheet sets the screen at 0.9375rem, and em would count from the parent.
            screen.style.fontSize = cols < 34 ? `${0.9375 * cols / 34}rem` : '';
            // Whole pixels: browsers round a line of 14.4 px their own way, and the links then shift down the page.
            // At least 16 px: the link boxes are 44 px tall and their rows stand three lines apart, so a smaller line height lets them overlap.
            screen.style.lineHeight = `${Math.max(16, Math.round(parseFloat(getComputedStyle(screen).fontSize) * 1.2))}px`;
            return Math.max(34, cols);
        };
        let cols = fit(), lines = pageLines(cols);
        const add = (text, className) => { const span = element('span', className, null, text); cursor.before(span); return span; };
        let row = 0, budget = 0, speed = 14, last = 0;
        // The boxes stand next to each other in the same lines, so a link lies over its part of the drawing.
        const layer = element('div', 'links-over', dialog);
        // One <a> per link of the page, kept across redraws, so a resize does not throw the focus away.
        const linkElements = new Map();
        const placeLinks = () => {
            const areas = new Map(), letter = letterWidth(), style = getComputedStyle(screen), high = parseFloat(style.lineHeight);
            // Only the rows drawn so far: a link never lies over text that is not there yet.
            lines.slice(0, row).forEach((line, lineRow) => {
                let col = 0;
                for (const [text, , source] of line) {
                    if (source) {
                        const area = areas.get(source) ?? { left: col, right: 0, top: lineRow };
                        areas.set(source, { left: Math.min(area.left, col), right: Math.max(area.right, col + text.length), top: area.top, bottom: lineRow + 1 });
                    }
                    col += text.length;
                }
            });
            for (const [source, { left, right, top, bottom }] of areas) {
                let link = linkElements.get(source);
                if (!link) {
                    link = element('a', 'link', layer);
                    link.href = source.href;
                    link.rel = source.rel;
                    link.setAttribute('aria-label', (source.querySelector('h3, strong') ?? source).textContent.trim());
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
        };
        // A resize redraws only when the number of columns changed, and always places the links.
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
            placeLinks();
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
    setTimeout(() => { said.textContent = 'Congratulations... You figured it out! What did I tell you?!'; }, 250);
    show();
}

// The whole top bar counts as a tap; the links and buttons in it keep their own action.
bar.addEventListener('click', event => {
    if (event.target.closest('a:not(.top), button, [popover]'))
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
