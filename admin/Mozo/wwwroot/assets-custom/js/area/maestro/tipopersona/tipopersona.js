(function (tipopersona, $, undefined) {
    tipopersona.nameSpace = 'tipopersona.';

    tipopersona.getAll = function () {
        let filter = $('#DivTipoPersona').ToJson($(this).ToJson());
        $(filter).getX({
            url: 'Maestro/TipoPersona/GetAll', flLocal: true
        }).done(function (d) {
            $("#DivTipoPersona").html(d);
        }).always(function () {
            $('#DivTipoPersona .edita-tipopersona').click(tipopersona.insertAndUpdate);
        });
    };

    tipopersona.insertAndUpdate = function () {
        let data = $(this).data('codigo');
        if ($(this).is(':checked')) { data.CoEstReg = 1; } else { data.CoEstReg = 0; };
        $(data).postX({
            url:  'Maestro/TipoPersonaApi/InsertAndUpdate'
        }).done(function (d) {
            tipopersona.getAll();
        });
    };




}(window.tipopersona = window.tipopersona || {}, jQuery));

tipopersona.getAll();