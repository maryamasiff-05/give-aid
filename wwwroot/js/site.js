// Give-AID Interactive Enhancements

document.addEventListener("DOMContentLoaded", function () {
    // 1. Role-based login tab switcher
    const roleTabs = document.querySelectorAll("[data-role-tab]");
    const roleInput = document.getElementById("LoginRole");
    const roleHint = document.getElementById("roleLoginHint");
    const emailInput = document.getElementById("Email");

    if (roleTabs.length && roleInput) {
        roleTabs.forEach(tab => {
            tab.addEventListener("click", function () {
                roleTabs.forEach(t => t.classList.remove("active"));
                this.classList.add("active");
                const selectedRole = this.getAttribute("data-role-tab");
                roleInput.value = selectedRole;

                if (roleHint) {
                    if (selectedRole === "Admin") {
                        roleHint.innerHTML = '<i class="fa-solid fa-shield-halved me-1 text-orange"></i> Administrator sign-in redirects directly to the Give-AID Admin Control Panel.';
                    } else {
                        roleHint.innerHTML = '<i class="fa-solid fa-user-heart me-1 text-orange"></i> Member sign-in opens your personal Dashboard, donations, and programmes.';
                    }
                }
            });
        });
    }

    // 2. Quick donation amount preset buttons
    const amountPills = document.querySelectorAll("[data-amount-preset]");
    const amountField = document.getElementById("Amount");
    if (amountPills.length && amountField) {
        amountPills.forEach(btn => {
            btn.addEventListener("click", function () {
                amountField.value = this.getAttribute("data-amount-preset");
                amountPills.forEach(b => b.classList.remove("btn-ga-primary"));
                amountPills.forEach(b => b.classList.add("btn-ga-secondary"));
                this.classList.remove("btn-ga-secondary");
                this.classList.add("btn-ga-primary");
            });
        });
    }

    // 3. Simulated card number spacing formatter (never stores real cards)
    const cardInput = document.getElementById("SimulatedCardNumber");
    if (cardInput) {
        cardInput.addEventListener("input", function (e) {
            let digits = e.target.value.replace(/\D/g, "").substring(0, 16);
            let formatted = digits.replace(/(\d{4})(?=\d)/g, "$1 ");
            e.target.value = formatted;
        });
    }

    // 4. Gallery lightbox modal trigger
    const galleryModal = document.getElementById("galleryModal");
    if (galleryModal) {
        galleryModal.addEventListener("show.bs.modal", function (event) {
            const trigger = event.relatedTarget;
            if (!trigger) return;
            document.getElementById("galleryModalTitle").textContent = trigger.getAttribute("data-title") || "";
            document.getElementById("galleryModalImg").src = trigger.getAttribute("data-img") || "";
            document.getElementById("galleryModalDesc").textContent = trigger.getAttribute("data-desc") || "";
            document.getElementById("galleryModalCat").textContent = trigger.getAttribute("data-cat") || "";
        });
    }
});
