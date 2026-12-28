// Closes the list of the bar when a link is followed or the page is left. A popover closes on a
// press outside it or Escape, not when a link in it is followed, and a browser keeps a page in
// memory as it was left, so without this a list is still open after going back.
const close = () => document.querySelectorAll('.nav .menu').forEach(menu => menu.hidePopover?.());
window.addEventListener('pagehide', close);
document.addEventListener('click', event => {
    if (event.target.closest('a'))
        close();
});

// Escape closes the explanation of a term while the pointer and the focus stay where they are.
// It shows again when one of them comes back to the term, or on a press.
document.addEventListener('keydown', event => {
    if (event.key === 'Escape')
        document.querySelectorAll('.term:hover, .term:focus-within').forEach(term => term.classList.add('closed'));
});
const reopen = event => {
    const term = event.target.closest('.term');
    if (term && !term.contains(event.relatedTarget))
        term.classList.remove('closed');
};
for (const type of ['pointerover', 'focusin', 'click'])
    document.addEventListener(type, reopen);
