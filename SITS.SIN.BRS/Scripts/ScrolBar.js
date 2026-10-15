$(function () {

    $(".wrapper1").scroll(function () {
        $(".wrapper2")
            .scrollLeft($(".wrapper1").scrollLeft());
    });
    $(".wrapper2").scroll(function () {
        $(".wrapper1")
            .scrollLeft($(".wrapper2").scrollLeft());
    });

    $("#data tr").click(function () {
        $(this).addClass("selected").siblings().removeClass("selected");
    });
});


function runJs() {
    $(".wrapper1").scroll(function () {
        $(".wrapper2")
            .scrollLeft($(".wrapper1").scrollLeft());
    });
    $(".wrapper2").scroll(function () {
        $(".wrapper1")
            .scrollLeft($(".wrapper2").scrollLeft());
    });

    $(".trd").click(function () {
        $(this).addClass("selected");
    });
}

