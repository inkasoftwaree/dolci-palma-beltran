(function () {
    'use strict';
    var isMobile = {
        Android: function () {
            return navigator.userAgent.match(/Android/i);
        }
        , BlackBerry: function () {
            return navigator.userAgent.match(/BlackBerry/i);
        }
        , iOS: function () {
            return navigator.userAgent.match(/iPhone|iPad|iPod/i);
        }
        , Opera: function () {
            return navigator.userAgent.match(/Opera Mini/i);
        }
        , Windows: function () {
            return navigator.userAgent.match(/IEMobile/i);
        }
        , any: function () {
            return (isMobile.Android() || isMobile.BlackBerry() || isMobile.iOS() || isMobile.Opera() || isMobile.Windows());
        }
    };
    // Full Height
    var fullHeight = function () {
        if (!isMobile.any()) {
            $('.js-fullheight').css('height', $(window).height());
            $(window).resize(function () {
                $('.js-fullheight').css('height', $(window).height());
            });
        }
    };
    // Animations
    var contentWayPoint = function () {
        var i = 0;
        $('.animate-box').waypoint(function (direction) {
            if (direction === 'down' && !$(this.element).hasClass('animated')) {
                i++;
                $(this.element).addClass('item-animate');
                setTimeout(function () {
                    $('body .animate-box.item-animate').each(function (k) {
                        var el = $(this);
                        setTimeout(function () {
                            var effect = el.data('animate-effect');
                            if (effect === 'fadeIn') {
                                el.addClass('fadeIn animated');
                            }
                            else if (effect === 'fadeInLeft') {
                                el.addClass('fadeInLeft animated');
                            }
                            else if (effect === 'fadeInRight') {
                                el.addClass('fadeInRight animated');
                            }
                            else {
                                el.addClass('fadeInUp animated');
                            }
                            el.removeClass('item-animate');
                        }, k * 200, 'easeInOutExpo');
                    });
                }, 100);
            }
        }, {
            offset: '85%'
        });
    };
    // Burger Menu 
    var burgerMenu = function () {
        $('.js-boga-nav-toggle').on('click', function (event) {
            event.preventDefault();
            var $this = $(this);
            if ($('body').hasClass('offcanvas')) {
                $this.removeClass('active');
                $('body').removeClass('offcanvas');
            }
            else {
                $this.addClass('active');
                $('body').addClass('offcanvas');
            }
        });
    };
    // outside of offcanvass
    var mobileMenuOutsideOn = function () {
        $(document).on(function (e) {
            var container = $("#boga-aside, .js-boga-nav-toggle");
            if (!container.is(e.target) && container.has(e.target).length === 0) {
                if ($('body').hasClass('offcanvas')) {
                    $('body').removeClass('offcanvas');
                    $('.js-boga-nav-toggle').removeClass('active');
                }
            }
        });
        $(window).scroll(function () {
            if ($('body').hasClass('offcanvas')) {
                $('body').removeClass('offcanvas');
                $('.js-boga-nav-toggle').removeClass('active');
            }
        });
    };
    // Sub Menu 
    $('#boga-main-menu li.boga-sub>a').on('click', function () {
        $(this).removeAttr('href');
        var element = $(this).parent('li');
        if (element.hasClass('open')) {
            element.removeClass('open');
            element.find('li').removeClass('open');
            element.find('ul').slideUp();
        }
        else {
            element.addClass('open');
            element.children('ul').slideDown();
            element.siblings('li').children('ul').slideUp();
            element.siblings('li').removeClass('open');
            element.siblings('li').find('li').removeClass('open');
            element.siblings('li').find('ul').slideUp();
        }
    });
    $('#boga-main-menu>ul>li.boga-sub>a').append('<span class="holder"></span>');
    // Slider
    var sliderMain = function () {
        $('#boga-hero .flexslider').flexslider({
            animation: "fade"
            , slideshowSpeed: 7000
            , directionNav: true
            , start: function () {
                setTimeout(function () {
                    $('.slider-text').removeClass('animated fadeInUp');
                    $('.flex-active-slide').find('.slider-text').addClass('animated fadeInUp');
                }, 500);
            }
            , before: function () {
                setTimeout(function () {
                    $('.slider-text').removeClass('animated fadeInUp');
                    $('.flex-active-slide').find('.slider-text').addClass('animated fadeInUp');
                }, 500);
            }
        });
    };
    // Sticky 
    var stickyFunction = function () {
        var h = $('.image-content').outerHeight();
        if ($(window).width() <= 992) {
            $("#sticky_item").trigger("sticky_kit:detach");
        }
        else {
            $('.sticky-parent').removeClass('stick-detach');
            $("#sticky_item").trigger("sticky_kit:detach");
            $("#sticky_item").trigger("sticky_kit:unstick");
        }
        $(window).resize(function () {
            var h = $('.image-content').outerHeight();
            $('.sticky-parent').css('height', h);
            if ($(window).width() <= 992) {
                $("#sticky_item").trigger("sticky_kit:detach");
            }
            else {
                $('.sticky-parent').removeClass('stick-detach');
                $("#sticky_item").trigger("sticky_kit:detach");
                $("#sticky_item").trigger("sticky_kit:unstick");
                $("#sticky_item").stick_in_parent();
            }
        });
        $('.sticky-parent').css('height', h);
        $("#sticky_item").stick_in_parent();
    };
    // Document on load.
    $(function () {
        fullHeight();
        contentWayPoint();
        burgerMenu();
        mobileMenuOutsideOn();
        sliderMain();
        stickyFunction();
    });
    // Sections background image from data background
    var pageSection = $(".bg-img, section");
    pageSection.each(function (indx) {
        if ($(this).attr("data-background")) {
            $(this).css("background-image", "url(" + $(this).data("background") + ")");
        }
    });
    // Testimonials owlCarousel
    $('.testimonials .owl-carousel').owlCarousel({
        loop:true,
        margin: 30,
        mouseDrag:true,
        autoplay:false,
        dots: false,
        nav: true,
        navText: ["<span class='lnr fa fa-angle-left'></span>","<span class='lnr fa fa-angle-right'></span>"],
        responsiveClass:true,
        responsive:{
            0:{
                items:1,
            },
            600:{
                items:2
            },
            1000:{
                items:2
            }
        }
    });
    // Clients owlCarousel
    $('.clients .owl-carousel').owlCarousel({
        loop:true,
        margin: 60,
        mouseDrag:true,
        autoplay:true,
        dots: false,
        responsiveClass:true,
        responsive:{
            0:{
                margin: 10,
                items:2
            },
            600:{
                items:3
            },
            1000:{
                items:5
            }
        }
    });
    // Team owlCarousel
    $('.team .owl-carousel').owlCarousel({
        loop: true,
        margin: 0,
        autoplay: false,
        dots: true,
        responsiveClass:true,
        responsive:{
            0:{
                items:1,
                autoplay:true,
            },
            600:{
                items:2,
                autoplay:true,
            },
            1000:{
                items:3,
                autoplay:false,
            }
        }
    });
     // Accordion
    $(".accordion").on("click",".title", function () {
        $(this).next().slideDown();
        $(".accordion-info").not($(this).next()).slideUp();

    });
    $(".accordion").on("click",".item", function () {
        $(this).addClass("active").siblings().removeClass("active");

    });
    // img zoom
     $(".img-zoom").magnificPopup({
    type: "image"
    , closeOnContentClick: !0
    , mainClass: "mfp-fade"
    , gallery: {
        enabled: !0
        , navigateByImgClick: !0
        , preload: [0, 1]
    }
})
    // event binding 
    var buttons = document.querySelectorAll(".btn .btn-contact .ul1 .tags .accordion");
    for(var i = 0; i < buttons.length; i++) {
      var button = buttons[i];
      button.addEventListener("on", function() {
        if(!button.classList.contains("active"))
          button.classList.add("active");
        else
          button.classList.remove("active");
      });
    }

}());


$.fn.postX = function (customConfig) {
    debugger
    let defaultConfig = {
        url: null,
        method: 'POST',
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        data: null,
        async: true,
        flArray: 0
    };
    let config = $.extend({}, defaultConfig, customConfig);
    let data = {};
    if (config.flArray === 0) {
        data = $(this).get(0);
    } else {
        data = $(this).get();
    }
    delete config.flArray;
    config.data = JSON.stringify(data);

    return $.ajax(config);

};

$.fn.getX = function (customConfig) {
    let data = $(this).get(0);
    let defaultConfig = {
        method: 'GET'
    };
    let config = $.extend({}, defaultConfig, customConfig);
    config.data = data;
    //config.data = JSON.stringify(data);

    // data: JSON.stringify(data)
    // url
    return $.ajax(config);
};



$.fn.ToJson = function (jsonDataExtra = null) {
    let IdContainer = $(this).attr('id');
    let EsFormulario = $(this).is("form"); //true or false $(this).prev().is("form")
    let EsBoton = $(this).is("button");
    let EsA = $(this).is("a");
    let EsI = $(this).is("i");
    let EsDiv = $(this).is("div");
    let returnArray = {};
    if (EsFormulario || EsDiv) {
        //let Index = -1;
        $("#" + IdContainer + " input, #" + IdContainer + " select, #" + IdContainer + " textarea").each(function (index, control) {
            // let control = this;
            if ($(control).is("input")) {

                if ($(control).prop("type") === "text" || $(control).prop("type") === "datetime" || $(control).prop("type") === "date") {
                    returnArray[$(control).prop("name")] = $(control).val();
                } else if ($(control).prop("type") === "number") {
                    if ($(control).data("type") === 'float') {
                        returnArray[$(control).prop("name")] = ToFloat($(control).val());
                    } else {
                        returnArray[$(control).prop("name")] = ToInt($(control).val());
                    }
                } else if ($(control).prop("type") === "checkbox") {
                    if ($(control).is(':checked')) {
                        returnArray[$(control).prop("name")] = 1;
                    } else {
                        returnArray[$(control).prop("name")] = 0;
                    }
                } else if ($(control).prop("type") === "password") {
                    returnArray[$(control).prop("name")] = $(control).val();
                } else if ($(control).prop("type") === "email") {
                    returnArray[$(control).prop("name")] = $(control).val();
                } else if ($(control).prop("type") === "tel") {
                    returnArray[$(control).prop("name")] = $(control).val();
                } else if ($(control).prop("type") === "time") {
                    returnArray[$(control).prop("name")] = $(control).val();
                }
                //email
                //

            } else if ($(control).is("select")) {
                if ($(control).data("type") === 'int') {
                    returnArray[$(control).prop("name")] = ToInt($(control).val());
                } else {
                    returnArray[$(control).prop("name")] = $(control).val();
                }
            } else if ($(control).is("textarea")) {
                returnArray[$(control).prop("name")] = $(control).val();
            }



        });
        let Codigo = null;

        if (IdContainer === null || IdContainer === undefined) {
            Codigo = $(this).data('codigo');
        } else {
            Codigo = $('#' + IdContainer).data('codigo');
        }

        if (Nvl(Codigo, -1) !== -1) {
            let ParametroJson = Codigo;
            if (typeof Codigo === 'string') {
                ParametroJson = $.parseJSON(Codigo);
            }
            returnArray = $.extend({}, returnArray, ParametroJson);
        }
    }
    else if (EsBoton === true || EsA === true || EsI === true) {
        if ($(this).data('codigo') !== null !== $(this).data('codigo') !== undefined) {
            returnArray = $(this).data('codigo');
        }
    }
    else {
        let Item = this.get(0);
        if (Item !== undefined) {
            returnArray = Nvl(Item.codigo, {});
        }
    }

    return jsonDataExtra === null ? returnArray : $.extend({}, returnArray, jsonDataExtra);

};

DefaultOptionValidate = {
    //validateHiddenInputs: false,
    errorClass: "text-danger",
    validClass: "text-success",
    //errorElement: "small",
    rules: {
        field: {
            alphanumeric: true
        }
    },

    //wrapper: "p class='text-left'",
    ignoreTitle: true,
    highlight: function (element) { $(element).addClass('border-danger'); },
    unhighlight: function (element) {
        $(element).removeClass('border-danger');
        //$(element).addClass('border-success');
    },
    errorPlacement: function (error, element) {
        // if the input has a prepend or append element, put the validation msg after the parent div success
        if (element.parent().hasClass('input-group')) {
            error.insertAfter(element.parent());
            // else just place the validation message immediatly after the input
        } else {
            error.insertAfter(element);
        }
    }
};
function Nvl(NoValor, NoNulo) {
    if (typeof NoValor === 'undefined' || NoValor === null || NoValor === '' || NoValor === undefined) {
        return NoNulo;
    } else {
        return NoValor;
    }
}




$.fn.tablaFuncional = function (param) {
    let config = {
        pagina: 1,
        idTabla: null,
        data: null
    };
    $.extend(config, param);
    if (config.idTabla === null) {
        config.idTabla = $(this).attr('id');
    }
    let IdCss = config.idTabla;
    if (config.idTabla !== undefined && config.idTabla !== null) {
        IdCss = IdCss.toLowerCase();
    }

    var context = window;


    let namespaces = config.funcion.split(".");
    let func = namespaces.pop();
    for (let i = 0; i < namespaces.length; i++) {
        context = context[namespaces[i]];
    }

    debugger
    // context[func]
    //PgCTblPersona
    $('#PgC' + config.idTabla).unbind("click").on('click', 'a', context[func]);
    //$('.pg' + IdCss).unbind("click").on('click','a', onClickPaginaTablaFuncional);

};


Number.prototype.toInt = function (nullInt = null) {
    let number = this;
    if (this === undefined || number === null) {
        return nullInt === null ? null : nullInt;
    }
    number = parseInt(number, 10);
    if (isNaN(number)) {
        return nullInt === null ? null : nullInt;
    }
    return parseInt(number, 10);
}

String.prototype.toInt = function (nullInt = null) {
    let number = this;
    if (this === undefined || number === null) {
        return nullInt === null ? null : nullInt;
    }
    number = parseInt(number, 10);
    if (isNaN(number)) {
        return nullInt === null ? null : nullInt;
    }
    return parseInt(number, 10);
} 

function ToInt(Numero) {
    if (Numero === undefined) { return null; }
    if (Numero === null) { return null; }
    Numero = parseInt(Numero, 10);
    if (isNaN(Numero)) { return null; }
    return parseInt(Numero, 10);
}