window.taskMyTime = {
    hide: function (id) {
        var result = document.querySelector("#" + id);
        if(result != null)
        {
            if(result.className.indexOf("hidden") == -1)
            {
                result.className += " hidden";
            }
        }
    },
    unhide: function (id) {
        var result = document.querySelector("#" + id);
        if(result != null)
        {
            if(result.className.indexOf("hidden") != -1)
            {
                result.className = result.className.replaceAll("hidden","");
            }
        }
    }
};