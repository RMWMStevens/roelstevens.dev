// The arrow keys, a swipe and the two arrow buttons go to the previous or next picture of a popup's row.
// Without this script the popups still open and close: the browser does that by itself.
const popups = [...document.querySelectorAll('.whole')];
const frameOf = popup => popup.querySelector('.frame');

function step(popup, by, button) {
    const row = popups.filter(other => other.dataset.row === popup.dataset.row);
    const next = row[(row.indexOf(popup) + by + row.length) % row.length];
    if (next === popup)
        return;

    popup.hidePopover();
    // The browser gives the focus back to this small picture when the popup closes, and the page follows.
    document.querySelector(`.picture[popovertarget="${next.id}"]`).focus();
    next.showPopover();
    if (button) {
        next.querySelector(button).focus();
    }
}

// On a phone a wide picture is wider than the screen: whether there is more of it on that side.
function hasMore(frame, by) {
    return by < 0 ? frame.scrollLeft > 1 : frame.scrollLeft + frame.clientWidth < frame.scrollWidth - 1;
}

function onKey(event) {
    const by = { ArrowLeft: -1, ArrowRight: 1 }[event.key];
    const popup = popups.find(popup => popup.matches(':popover-open'));
    if (!by || !popup || event.altKey || event.ctrlKey || event.metaKey || event.shiftKey)
        return;

    event.preventDefault();
    const frame = frameOf(popup);
    if (hasMore(frame, by)) {
        frame.scrollBy({ left: by * frame.clientWidth * 0.8 });
    } else {
        step(popup, by);
    }
}

function listenForSwipes(popup) {
    const frame = frameOf(popup);
    let start = null;
    popup.addEventListener('touchstart', event => {
        // Two fingers zoom, and in a zoomed page one finger moves the page.
        const single = event.touches.length === 1 && (window.visualViewport?.scale ?? 1) < 1.01;
        const { clientX: x, clientY: y } = event.touches[0];
        start = single ? { x, y, more: { [-1]: hasMore(frame, -1), 1: hasMore(frame, 1) } } : null;
    }, { passive: true });
    popup.addEventListener('touchcancel', () => { start = null; });
    popup.addEventListener('touchend', event => {
        if (!start)
            return;
        const x = event.changedTouches[0].clientX - start.x;
        const y = event.changedTouches[0].clientY - start.y;
        const by = x < 0 ? 1 : -1;
        if (Math.abs(x) > 50 && Math.abs(x) > 2 * Math.abs(y) && !start.more[by]) {
            step(popup, by);
        }
        start = null;
    });
}

if ('popover' in HTMLElement.prototype) {
    for (const popup of popups) {
        for (const [button, by] of [['.previous', -1], ['.next', 1]]) {
            const arrow = popup.querySelector(button);
            if (!arrow)
                continue;
            arrow.hidden = false;
            arrow.addEventListener('click', () => step(popup, by, button));
        }
        listenForSwipes(popup);
    }
    document.addEventListener('keydown', onKey);
}
