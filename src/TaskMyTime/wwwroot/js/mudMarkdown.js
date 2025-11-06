window.mudMarkdown = {
    editors: {},

    init: function (id, dotnetRef, initialValue, isDark) {
        const el = document.getElementById(id);
        const easyMDE = new EasyMDE({
            element: el,
            initialValue: initialValue ,
            spellChecker: false,
            status: false,
            toolbar: false
        });
        this.editors[id] = { mde: easyMDE, dotnetRef: dotnetRef };
        easyMDE.codemirror.on("change", () => {
            dotnetRef.invokeMethodAsync("OnMarkdownChanged", easyMDE.value());
        });

        // Aggiunge la classe tema
        const cm = easyMDE.codemirror.getWrapperElement();
        cm.classList.add(isDark ? "mud-theme-dark" : "mud-theme-light");
    },
    getValue: function (id) {
        return this.editors[id]?.mde?.value() || "";
    },

    setValue: function (id, value) {
        const editor = this.editors[id];
        if (editor) editor.mde.value(value);
    }
};
