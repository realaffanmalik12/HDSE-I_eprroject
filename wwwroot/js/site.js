// Close the mobile navigation after choosing a link.
document.addEventListener("DOMContentLoaded", () => {
    const nav = document.getElementById("siteNav");
    if (!nav) return;

    const closeIfMobile = () => {
        if (window.innerWidth >= 1200) return;
        if (!nav.classList.contains("show") || !window.bootstrap) return;
        window.bootstrap.Collapse.getOrCreateInstance(nav).hide();
    };

    nav.querySelectorAll(".main-nav a, .nav-mobile-extra a").forEach((link) => {
        link.addEventListener("click", closeIfMobile);
    });
});
