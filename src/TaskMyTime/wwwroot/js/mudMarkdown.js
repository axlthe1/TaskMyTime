window.mudMarkdown = {
    editors: {},

    init: function (id, dotnetRef, initialValue, isDark) {
        const el = document.getElementById(id);
        if(this.editors[id] == null){
            const easyMDE = new EasyMDE({
                element: el,
                initialValue: initialValue ,
                spellChecker: false,
                status: false,
                toolbar: false,
                autofocus:true,
                previewRender: function (plainText, preview) {
                // Usa il parser interno di EasyMDE (Marked.js)
                const html = this.parent.markdown(plainText);

                // Inserisci il risultato
                preview.innerHTML = html;

                // Applica la colorazione del codice
                preview.querySelectorAll('pre code').forEach(block => {
                    hljs.highlightElement(block);
                });

                return preview.innerHTML;
            }
            });
            this.editors[id] = { mde: easyMDE, dotnetRef: dotnetRef };
            easyMDE.codemirror.on("change", () => {
                dotnetRef.invokeMethodAsync("OnMarkdownChanged", easyMDE.value());
            });
            const cm = easyMDE.codemirror.getWrapperElement();
            cm.classList.add(isDark ? "mud-theme-dark" : "mud-theme-light");
        }
        else{
            this.editors[id].mde.value(initialValue);
            dotnetRef.invokeMethodAsync("OnInitializedEditor");
        }
        

        // Aggiunge la classe tema
        
    },
    getValue: function (id) {
        return this.editors[id]?.mde?.value() || "";
    },

    setValue: function (id, value) {
        const editor = this.editors[id];
        if (editor) editor.mde.value(value);
    }
};



