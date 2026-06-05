(function (persona, $, undefined) {
    persona.nameSpace = 'persona.';
    persona.flModal = 0; 

    persona.init = function (_flModal = 0) {
        persona.flModal = _flModal;
        $('#BtnPersonaNuevo').unbind("click").on('click', persona.getById);

        if (persona.flModal === 0) {
            $('#FrmPersonaIndex i[id=BtnPersonaBusca]').removeAttr('onclick').attr('onclick', 'javascript: ' + persona.nameSpace + 'getAll()');

            $('#FrmPersonaIndex select[id=CoEmpresa]').removeAttr('onchange').attr('onchange', 'javascript: ' + persona.nameSpace + 'loadModulo()');
            $('#FrmPersonaIndex select[id=CoModulo]').removeAttr('onchange').attr('onchange', 'javascript: ' + persona.nameSpace + 'loadTipoPersona2()');
            $('#FrmPersonaIndex').unbind('keypress').on('keypress', '#NoPersona', persona.getAll2);
        } else if (persona.flModal === 1) {
            $('#FrmPersonaIndex i[id=BtnPersonaBusca]').removeAttr('onclick').attr('onclick', 'javascript: ' + persona.nameSpace + 'getAllModal()');
            $('#FrmPersonaIndex').unbind('keypress').on('keypress', '#NoPersona', persona.getAllModal2);
            persona.getAllModal()
        }
    };


    persona.getAll2 = function (e) {
        let code = e.keyCode || e.which;       
        if (code === 13) {
            e.preventDefault();
            persona.getAll();
        }
    };

    persona.getAllModal2 = function (e) {
        let code = e.keyCode || e.which;
        if (code === 13) {
            e.preventDefault();
            persona.getAllModal();
        }
    };

    persona.getAllModal = function () {
        let filter = $("#FrmPersonaIndex").ToJson($(this).ToJson());
        $(filter).getX({
            url: 'Maestro/Persona/GetAllModal', flLocal: true
        }).done(function (d) {
            $("#DivPersona").html(d);
        }).always(function () {
            $('#DivPersona > #TblPersona').tablaFuncional({ funcion: persona.nameSpace + 'getAllModal' });
            $('#DivPersona a[data-toggle="edit-persona"]').unbind("click").on('click', persona.getById);

            let filter2 = $("#FrmPersonaIndex").ToJson();
            $('#DivPersona a[data-toggle="select-persona"]').unbind("click").on('click', filter2, MZUtil.getPersona);
        });
    };

    persona.getAll = function () {
        let filter = $("#FrmPersonaIndex").ToJson($(this).ToJson());       
        $(filter).getX({
            url: 'Maestro/Persona/GetAll',  flLocal: true
        }).done(function (d) {
            $("#DivPersona").html(d);
        }).always(function () {
            $('#DivPersona > #TblPersona').tablaFuncional({ funcion: persona.nameSpace + 'getAll' });
            $({
                idContainer: 'DivPersona', nameSpace: 'persona',
                list:
                    [
                        { command: 'state', function: 'updateState' },
                        { command: 'delete', function: 'delete' }
                    ]
            }).confirm();
            $('#DivPersona a[data-toggle="edit-persona"]').unbind("click").on('click', persona.getById);
            $('#DivPersona .load-img-persona').loadImage();
        });
    };

    persona.getById = function () {
        let filter = $("#FrmPersonaIndex").ToJson($(this).ToJson());

        $(filter).getX({
            url: 'Maestro/Persona/GetById', flLocal: true
        }).done(function (d) {
            var WinPersonaGet = new WinX({
                Id: 'PersonaGet',
                Titulo: 'Mantenimiento - ' + (Nvl(filter.TxDescripcion, -1) === -1 ? 'Persona' : filter.TxDescripcion),
                Tamano: Mozo.LargoModal.Grande,
                BotonGraba: {
                    Funcion: persona.nameSpace + 'insertAndUpdate'
                }
            }).Muestra(d);
        }).always(function () {
            $('#FrmPersonaGet').validate(DefaultOptionValidate);
            $('#FrmPersonaGet').Ubigeo();
            $('button[data-toggle="index-form"]').index();
            persona.loadTipoPersona();
        });
    };

    persona.insertAndUpdate = function () {
        if ($("#FrmPersonaGet").valid()) {
            let data = $("#FrmPersonaGet").ToJson();
            data.Archivo = $("#FrmPersonaGet input[id=NoArchivo]").data('archivo');
            $(data).postX({
                url: 'Maestro/PersonaApi/' + MZUtil.accion(data)
            }).done(function (item) {    
                msgExito();
                persona.getById.call({ codigo: item });
                if (persona.flModal === 1) {
                    persona.getAllModal.call({ codigo: PaginaActiva('TblPersona') });
                } else {
                    persona.getAll.call({ codigo: PaginaActiva('TblPersona') });
                }
                
                //persona.getAll.call({ codigo: PaginaActiva('TblPersona') });
            });
        }
    };


    persona.delete = function () {
        $($(this).get(0)).postX({
            url: 'Maestro/PersonaApi/Delete'
        }).always(persona.getAll);
    };

    persona.updateState = function () {
        $($(this).get(0)).postX({
            url: 'Maestro/PersonaApi/UpdateState'
        }).always(persona.getAll);
    };

   

    persona.loadImage = function () {
        let file = $(this).get(0);
        let NoArchivo = $("#FrmPersonaGet input[id=NoArchivo]");
        $(NoArchivo).val(file.NoArchivoConExtension());
        $(NoArchivo).data('archivo', file);
    };

    persona.loadTipoPersona = function () {
        let filter = $('#FrmPersonaGet').data('codigo');
        //let filter2 = $("#FrmPersonaIndex").data('codigo');
        //filter.CoTipoPersona = filter2.CoTipoPersona;
        $(filter).getX({
            url: 'Maestro/TipoPersona/Index', flLocal: true
        }).done(function (data) {
            $('#DivIndexTipoPersona').html(data);
        })
    };


    persona.loadModulo = function () {
        //$("#FrmTipoIndex div[id=DivTipo]").empty();
        let CoEmpresa = $("#FrmPersonaIndex select[id=CoEmpresa]");
        let CoModulo = $("#FrmPersonaIndex select[id=CoModulo]");
        let CoTipoPersona = $("#FrmPersonaIndex select[id=CoTipoPersona]");

        $(CoModulo).empty();
        $(CoTipoPersona).empty();

        $(CoModulo).append('<option>Módulo..</option>');
        $(CoTipoPersona).append('<option>Tipo persona..</option>');


        $({ "CoEmpresa": $(CoEmpresa).val().toInt() }).getX({
            url: 'Seguridad/EmpresaModuloApi/GetAllActivo',
        }).done(function (result) {
            $.each(result, function (i, Item) {
                $(CoModulo).append("<option value=" + Item.CoModulo + ">" + Item.NoModuloDescripcion + "</option>");
            });
        });
    };


    persona.loadTipoPersona2 = function () {
        let CoModulo = $("#FrmPersonaIndex select[id=CoModulo]");
        let CoTipoPersona = $("#FrmPersonaIndex select[id=CoTipoPersona]");

        $(CoTipoPersona).empty();
        $(CoTipoPersona).append('<option>Tipo persona..</option>');

        $({ "CoModulo": ToInt($(CoModulo).val()), "CoGrupo": Mozo.TipoGeneral.Maestro.TipoPersona }).getX({
            url: 'Maestro/TipoGeneralApi/GetAllActivoByModulo',
        }).done(function (result) {
            $.each(result, function (i, Item) {
                $(CoTipoPersona).append("<option value=" + Item.CoTipo + ">" + Item.NoTipo + "</option>");
            });
        });
    };



}(window.persona = window.persona || {}, jQuery));

