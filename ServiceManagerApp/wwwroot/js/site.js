// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.


document.addEventListener("DOMContentLoaded", () => {
    const delays = {
        "alert-success": 2500,
        "alert-warning": 4000,
        "alert-danger": 5500
    };

    document.querySelectorAll(".alert.alert-dismissible").forEach(alert => {
        const type = Object.keys(delays).find(cls => alert.classList.contains(cls));
        if (!type) return;

        setTimeout(() => {
            bootstrap.Alert.getOrCreateInstance(alert).close();
        }, delays[type]);
    });
});