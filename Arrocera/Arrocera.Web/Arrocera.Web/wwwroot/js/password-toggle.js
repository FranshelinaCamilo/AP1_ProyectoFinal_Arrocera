document.addEventListener("click", function (e) {
    var target = e.target instanceof Element ? e.target : null;
    var btn = target ? target.closest(".btn-toggle-password") : null;
    if (!btn) return;

    var box = btn.closest(".password-input-box");
    var input = box ? box.querySelector("input") : null;
    var icon = btn.querySelector("i");
    if (!input || !icon) return;

    var isPassword = input.getAttribute("type") === "password";
    input.setAttribute("type", isPassword ? "text" : "password");
    icon.classList.toggle("bi-eye", !isPassword);
    icon.classList.toggle("bi-eye-slash", isPassword);
});
