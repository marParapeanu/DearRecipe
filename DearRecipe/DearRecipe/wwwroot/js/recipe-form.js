(function () {
    const form = document.getElementById("recipe-form");
    if (!form) {
        return;
    }

    const input = document.getElementById("ingredient-input");
    const addButton = document.getElementById("add-ingredient");
    const list = document.getElementById("ingredient-list");
    const error = document.getElementById("ingredients-error");
    const publishButton = document.getElementById("publish-button");
    const maxLength = 100;
    const publishText = publishButton.textContent;
    const loadingText = publishButton.dataset.loadingText || "Publishing...";
    let isSubmitting = false;

    function showError(text) {
        error.textContent = text;
    }

    function createItem(text) {
        const item = document.createElement("li");
        item.className = "list-group-item d-flex justify-content-between align-items-center";

        const label = document.createElement("span");
        label.textContent = text;

        const hidden = document.createElement("input");
        hidden.type = "hidden";
        hidden.name = "Ingredients";
        hidden.value = text;

        const removeButton = document.createElement("button");
        removeButton.type = "button";
        removeButton.className = "btn btn-sm btn-outline-danger remove-ingredient";
        removeButton.setAttribute("aria-label", "Remove " + text);
        removeButton.textContent = "×";

        item.append(label, hidden, removeButton);
        return item;
    }

    function addIngredient() {
        const text = input.value.trim();

        if (text === "") {
            showError("Write an ingredient first.");
            return false;
        }

        if (text.length > maxLength) {
            showError("An ingredient can have at most " + maxLength + " characters.");
            return false;
        }

        list.appendChild(createItem(text));
        input.value = "";
        showError("");
        input.focus();
        return true;
    }

    addButton.addEventListener("click", addIngredient);

    input.addEventListener("keydown", function (event) {
        if (event.key === "Enter") {
            event.preventDefault();
            addIngredient();
        }
    });

    list.addEventListener("click", function (event) {
        const removeButton = event.target.closest(".remove-ingredient");
        if (removeButton) {
            removeButton.closest("li").remove();
        }
    });

    form.addEventListener("submit", function (event) {
        if (isSubmitting) {
            event.preventDefault();
            return;
        }

        if (input.value.trim() !== "" && !addIngredient()) {
            event.preventDefault();
            return;
        }

        if (list.querySelector("li") === null) {
            showError("Add at least one ingredient.");
            event.preventDefault();
            return;
        }

        if (window.jQuery && jQuery(form).valid && !jQuery(form).valid()) {
            return;
        }

        isSubmitting = true;
        publishButton.disabled = true;
        publishButton.textContent = loadingText;
    });

    window.addEventListener("pageshow", function (event) {
        if (event.persisted) {
            isSubmitting = false;
            publishButton.disabled = false;
            publishButton.textContent = publishText;
        }
    });
})();
