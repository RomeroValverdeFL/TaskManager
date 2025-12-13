document.addEventListener("DOMContentLoaded", () => {

    const form = document.getElementById("taskForm");
    const btn = document.getElementById("btnSave");

    if (!form || !btn) return;

    btn.addEventListener("click", async () => {

        const formData = new FormData(form);

        // 🔥 Obtener token antiforgery
        const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

        const response = await fetch(window.location.pathname, {
            method: "POST",
            body: formData,
            headers: {
                "X-Requested-With": "XMLHttpRequest",
                "RequestVerificationToken": token
            }
        });

        if (!response.ok) {
            alert("Error al guardar");
            return;
        }

        const result = await response.json();

        if (result.success) {
            window.location.href = "/Tasks";
        }
    });
});
