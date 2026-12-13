window.scrollCarousel = (elementId, direction) => {
    const el = document.getElementById(elementId);
    if (el) {
        el.scrollBy({ left: direction * el.clientWidth, behavior: 'smooth' });
    }
};
