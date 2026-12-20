// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
// Demo user switcher: post the form when another user is chosen.
// Demo kullanıcı seçici: başka kullanıcı seçilince formu gönder.
document.getElementById("userId")?.addEventListener("change", (event) => {
    event.target.form.submit();
});

// Ask before submitting forms marked with data-confirm (e.g. delete buttons).
// data-confirm ile işaretli formları göndermeden önce sor (ör. silme butonları).
document.querySelectorAll("form[data-confirm]").forEach((form) => {
    form.addEventListener("submit", (event) => {
        if (!confirm(form.dataset.confirm)) {
            event.preventDefault();
        }
    });
});
