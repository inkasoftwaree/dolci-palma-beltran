tipo.loadModulo = function () {
    //$("#FrmTipoIndex div[id=DivTipo]").empty();
    let CoEmpresa = $("#FrmTipoIndex select[id=CoEmpresa]");
    let CoModulo = $("#FrmTipoIndex select[id=CoModulo]");
    let CoGrupo = $("#FrmTipoIndex select[id=CoGrupo]");

    $(CoModulo).empty();
    $(CoGrupo).empty();

    $(CoModulo).append('<option>Modulo..</option>');
    $(CoGrupo).append('<option>Grupo..</option>');


    $({ "CoEmpresa": $(CoEmpresa).val().toInt() }).getX({
        url: 'Seguridad/EmpresaModuloApi/GetAllActivo'
    }).done(function (result) {
        $.each(result, function (i, Item) {
            $(CoModulo).append("<option value=" + Item.CoModulo + ">" + Item.NoModuloDescripcion + "</option>");
        });
    });
};

tipo.loadGrupo = function () {   
    let CoModulo = $("#FrmTipoIndex select[id=CoModulo]");
    let CoGrupo = $("#FrmTipoIndex select[id=CoGrupo]");

    $(CoGrupo).empty();
    $(CoGrupo).append('<option>Grupo..</option>');

    $({ "CoModulo": $(CoModulo).val().toInt() }).getX({
        url: 'Maestro/TipoApi/GetAllGrupo'
    }).done(function (result) {
        $.each(result, function (i, Item) {
            $(CoGrupo).append("<option value=" + Item.CoTipo + ">" + Item.NoTipo + "</option>");
        });
    });
};








