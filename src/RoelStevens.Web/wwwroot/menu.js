// Closes the lists of the bar when a link is followed or the page is left. A popover closes on a
// press outside it or Escape, not when a link in it is followed, and a browser keeps a page in
// memory as it was left, so without this a list is still open after going back.
const close = () => document.querySelectorAll('.nav .menu').forEach(menu => menu.hidePopover?.());
window.addEventListener('pagehide', close);
document.addEventListener('click', event => {
    if (event.target.closest('a'))
        close();
});
