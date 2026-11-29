$(document).on("click", "#copy-key", function () {
    var text = $("#new-key").text().trim();

    // navigator.clipboard only works on https or localhost, so keep a fallback
    if (navigator.clipboard && window.isSecureContext) {
        navigator.clipboard.writeText(text).then(function () {
            $("#copy-msg").text("Copied.");
        });
    } else {
        var range = document.createRange();
        range.selectNodeContents(document.getElementById("new-key"));
        var sel = window.getSelection();
        sel.removeAllRanges();
        sel.addRange(range);
        document.execCommand("copy");
        $("#copy-msg").text("Copied.");
    }
});