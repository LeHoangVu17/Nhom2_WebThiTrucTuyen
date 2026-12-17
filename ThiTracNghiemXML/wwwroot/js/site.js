(() => {
    // 1. Mobile sidebar drawer for admin/lecturer layout
    const sidebar = document.getElementById("appSidebar");
    const sidebarToggle = document.getElementById("sidebarToggle");
    const sidebarClose = document.getElementById("sidebarClose");
    const backdrop = document.getElementById("sidebarBackdrop");

    function setSidebarOpen(open) {
        if (!sidebar || !sidebarToggle) return;
        sidebar.classList.toggle("is-open", open);
        if (backdrop) backdrop.classList.toggle("is-open", open);
        sidebarToggle.setAttribute("aria-expanded", String(open));

        if (open && sidebarClose) {
            sidebarClose.focus();
        } else if (!open && document.activeElement && sidebar.contains(document.activeElement)) {
            sidebarToggle.focus();
        }
    }

    if (sidebarToggle && sidebar) {
        sidebarToggle.addEventListener("click", () => {
            const isOpen = sidebar.classList.contains("is-open");
            setSidebarOpen(!isOpen);
        });

        if (sidebarClose) {
            sidebarClose.addEventListener("click", () => setSidebarOpen(false));
        }
        if (backdrop) {
            backdrop.addEventListener("click", () => setSidebarOpen(false));
        }

        document.addEventListener("keydown", (event) => {
            if (event.key === "Escape" && sidebar.classList.contains("is-open")) {
                setSidebarOpen(false);
            }
        });
    }

    // 2. Mobile header menu for student layout
    const studentToggle = document.getElementById("studentNavToggle");
    const studentControls = document.getElementById("studentHeaderControls");

    if (studentToggle && studentControls) {
        studentToggle.addEventListener("click", () => {
            const isOpen = studentControls.classList.toggle("is-open");
            studentToggle.setAttribute("aria-expanded", String(isOpen));
        });
    }

    // 3. Accessible password visibility toggle
    document.querySelectorAll("[data-toggle-password]").forEach((btn) => {
        btn.addEventListener("click", () => {
            const targetId = btn.getAttribute("data-toggle-password");
            const input = targetId ? document.getElementById(targetId) : null;
            if (!input) return;

            const show = input.type === "password";
            input.type = show ? "text" : "password";
            btn.setAttribute("aria-pressed", String(show));
            btn.textContent = show ? "Ẩn" : "Hiện";
        });
    });

    // 4. Double-submit lock after valid form submission
    document.querySelectorAll("form[data-submit-lock]").forEach((form) => {
        form.addEventListener("submit", () => {
            if (typeof form.checkValidity === "function" && !form.checkValidity()) {
                return;
            }
            const submitBtn = form.querySelector('button[type="submit"], button:not([type])');
            if (!submitBtn || submitBtn.disabled) return;

            const loadingText = submitBtn.getAttribute("data-loading-text");
            if (loadingText) {
                submitBtn.textContent = loadingText;
            }
            submitBtn.disabled = true;
        });
    });
})();
