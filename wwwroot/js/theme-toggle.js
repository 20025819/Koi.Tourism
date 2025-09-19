(function () {
    const KEY = "koi-theme";
    const root = document.body;
    // apply saved theme early
    const saved = localStorage.getItem(KEY);
    if (saved === "dark") { root.classList.add("theme-dark"); }

    window.toggleTheme = function () {
        const dark = root.classList.toggle("theme-dark");
        localStorage.setItem(KEY, dark ? "dark" : "light");
    };
})();
