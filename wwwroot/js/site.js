document.addEventListener("DOMContentLoaded", () => {
    let current = location.pathname.split("/")[1]?.toLowerCase() || "trangchu";
    if (current === "xacthucpheduyet") {
        current = document.getElementById("approval")?.dataset.kind === "DonHang" ? "pheduyetdonhang" : "pheduyetyeucau";
    }
    document.querySelectorAll(".side-nav a").forEach(link => {
        const controller = new URL(link.href).pathname.split("/")[1]?.toLowerCase() || "trangchu";
        const active = controller === current;
        link.classList.toggle("active", active);
        if (active) link.setAttribute("aria-current", "page");
    });
    document.querySelector(".nav-toggle")?.addEventListener("click", event => {
        const open = document.body.classList.toggle("menu-open");
        event.currentTarget.setAttribute("aria-expanded", String(open));
    });
    const colors = { "Bản nháp": "Nhap", "Chờ phê duyệt": "ChoPheDuyet", "Đã phê duyệt": "DaPheDuyet",
        "Từ chối": "TuChoi", "Đã hủy": "DaHuy", "Đã giao một phần": "ChoPheDuyet", "Đã giao đủ": "DaPheDuyet" };
    document.querySelectorAll(".badge").forEach(badge => {
        const status = colors[badge.textContent.trim()];
        if (status) { badge.dataset.status = status; badge.classList.add("status-pill"); }
    });
});
