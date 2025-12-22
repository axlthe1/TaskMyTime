window.wysimarkInterop = {
    editors: {},

    init: function (elementId, initialValue, dotNetHelper) {
        if (!window.Wysimark) {
            console.error("Wysimark non trovato. Controlla il link allo script.");
            return;
        }

        const el = document.getElementById(elementId);
        if (!el) return;

        const editor = window.Wysimark.create(el, {
            value: initialValue || "",
            placeholder: "Scrivi il tuo testo...",
            onChange: (value) => {
                dotNetHelper.invokeMethodAsync("OnWysimarkChanged", value);
            }
        });

        this.editors[elementId] = editor;
    },

    getValue: function (elementId) {
        return this.editors[elementId]?.getMarkdown() || "";
    },

    setValue: function (elementId, value) {
        this.editors[elementId]?.setMarkdown(value || "");
    }
};