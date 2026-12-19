(() => {
    const storageKey = "thu-mua-theme";
    const root = document.documentElement;

    function applyTheme(theme) {
        const dark = theme === "dark";
        root.dataset.theme = dark ? "dark" : "light";
        const toggle = document.getElementById("theme-toggle");
        toggle?.setAttribute("aria-pressed", String(dark));
        toggle?.setAttribute("aria-label", dark ? "Chuyển sang nền sáng" : "Chuyển sang nền tối");
    }

    try {
        applyTheme(localStorage.getItem(storageKey));
    } catch {
        applyTheme("light");
    }

    document.addEventListener("DOMContentLoaded", () => {
        const toggle = document.getElementById("theme-toggle");
        if (!toggle) return;

        applyTheme(root.dataset.theme);
        toggle.hidden = false;
        toggle.addEventListener("click", () => {
            const theme = root.dataset.theme === "dark" ? "light" : "dark";
            applyTheme(theme);

            try {
                localStorage.setItem(storageKey, theme);
            } catch {
                // Theme switching still works on this page when browser storage is unavailable.
            }
        });
    });

    window.addEventListener("storage", (event) => {
        if (event.key === storageKey || event.key === null) applyTheme(event.newValue);
    });
})();
