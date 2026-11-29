$(document).on("click", ".toggle-btn", function () {
    var btn = $(this);
    var newState = !btn.data("enabled");
    var url = $("#endpoints-card").data("toggle-url");

    $.post(url, {
        id: btn.data("id"),
        isEnabled: newState,
        __RequestVerificationToken: $("input[name='__RequestVerificationToken']").val()
    })
        .done(function () {
            btn.data("enabled", newState);
            btn.find(".toggle-text").text(newState ? "Enabled" : "Disabled");
            btn.find(".led").toggleClass("ok", newState).toggleClass("warn", !newState);
        })
        .fail(function () {
            alert("Could not update status.");
        });
});