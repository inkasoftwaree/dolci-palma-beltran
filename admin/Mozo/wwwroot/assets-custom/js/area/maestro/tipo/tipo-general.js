
(function (tipo, $, undefined) {
    tipo.nameSpace = 'tipo.';


    tipo.paramOk = function () {

        let filter = $("#FrmTipoIndex").ToJson($(this).ToJson());
        $('#DivTipo').empty();
        if (Nvl(filter.CoEmpresa, -100) === -100 || Nvl(filter.CoModulo, -100) === -100 || Nvl(filter.CoGrupo, -100) === -100) {
           // msgAdvertencia('Seleccione Empresa, Modulo o Grupo');
            $('#FrmTipoIndex button[id=BtnBuscaTipo]').hide();
            $('#BtnNuevoTipo').hide();
           
            return false;
        } else {
            $('#FrmTipoIndex button[id=BtnBuscaTipo]').show();
            $('#BtnNuevoTipo').show();
            return true
        }

    };


    tipo.getAll2 = function (e) {
        let code = e.keyCode || e.which;
        if (code === 13) {
            e.preventDefault();
            tipo.getAll();
        }
    };


    tipo.getAll = function () {
        let filter = $("#FrmTipoIndex").ToJson($(this).ToJson());
        $(filter).getX({
            url: 'Maestro/Tipo/GetAll', flLocal: true
        }).done(function (d) {
            $("#DivTipo").html(d.vista);
            $('#CoGrupoPadre').val(Nvl(d.entidad.CoGrupoPadre));
        }).always(function () {
            $('#DivTipo > #TblTipo').tablaFuncional({ funcion: tipo.nameSpace + 'getAll' });
            $({
                idContainer: 'DivTipo', nameSpace: 'tipo',
                list:
                    [
                        { command: 'state', function: 'updateState' },
                        { command: 'delete', function: 'delete' }
                    ]
            }).confirm();
            $('#DivTipo a[data-toggle="edit-tipo"]').unbind("click").on('click', tipo.getById);
            $('#DivTipo .ver-subtipo').unbind("click").on('click', tipo.indexTipo);
        });

    };

    tipo.getById = function () {
        let filter = $("#FrmTipoIndex").ToJson($(this).ToJson());
        $(filter).getX({
            url: 'Maestro/Tipo/GetById', flLocal: true
        }).done(function (d) {
            var WinTipoGet = new WinX({
                Id: 'TipoGet',
                Titulo: 'Mantenimiento',
                BotonGraba: {
                    Funcion: tipo.nameSpace + 'insertAndUpdate'
                }
            }).Muestra(d);
        }).always(function () {
            $('#FrmTipoGet').validate(DefaultOptionValidate);
        });
    };


    tipo.indexTipo = function () {
        let filter = $(this).ToJson();
        $(filter).getX({
            url: 'Maestro/Tipo/IndexHijo', flLocal:true
        }).done(function (d) {
            var WinIndexHijo = new WinX({
                Id: 'IndexHijo',
                Titulo: 'Sub Tipo - ' + d.entidad.NoTipo,
                Tamano: Mozo.LargoModal.Grande,
                BotonExtra: [
                    {
                        Tipo: Mozo.TipoBoton.Nuevo, Id: "BtnNuevoSubTipo", Funcion: "tipohijo.getById", Titulo: "Nuevo",
                        DataSet: { "CoEstadoPagina": Mozo.CoEstadoPagina.Nuevo }
                    }
                ]
            }).Muestra(d.vista);
        });
    };

  

    tipo.insertAndUpdate = function () {
        if ($("#FrmTipoGet").valid()) {
            let data = $("#FrmTipoGet").ToJson();
            $(data).postX({
                url: 'Maestro/TipoApi/' + MZUtil.accion(data)
            }).done(function (item) {     
               tipo.getById.call({ codigo: item });
               tipo.getAll.call({ codigo: PaginaActiva('TblTipo') });
            });
        }
    };


    tipo.delete = function () {
        $($(this).get(0)).postX({
            url: 'Maestro/TipoApi/Delete'
        }).always(tipo.getAll);
    };


    tipo.updateState = function () {
        $($(this).get(0)).postX({
            url: 'Maestro/TipoApi/UpdateState'
        }).always(tipo.getAll);
    };





    tipo.init = function () {
        $('#FrmTipoIndex select[id=CoEmpresa]').removeAttr('onchange').attr('onchange', 'javascript: ' + tipo.nameSpace + 'loadModulo()');
        $('#FrmTipoIndex select[id=CoModulo]').removeAttr('onchange').attr('onchange', 'javascript: ' + tipo.nameSpace + 'loadGrupo()');
        //$('#FrmTipoIndex select[id=CoGrupo]').removeAttr('onclick').attr('onclick', 'javascript: $("#FrmTipoIndex div[id = DivTipo]").empty();');
        $('#FrmTipoIndex i[id=BtnBuscaTipo]').removeAttr('onclick').attr('onclick', 'javascript: ' + tipo.nameSpace + 'getAll()');

        $('#FrmTipoIndex').unbind('keypress').on('keypress', '#NoTipo', tipo.getAll2);
      
        $('#BtnNuevoTipo').unbind("click").on('click', tipo.getById);

        $('#FrmTipoIndex select[id=CoEmpresa]').removeAttr('onclick').attr('onclick', 'javascript: ' + tipo.nameSpace + 'paramOk()');
        $('#FrmTipoIndex select[id=CoModulo]').removeAttr('onclick').attr('onclick', 'javascript: ' + tipo.nameSpace + 'paramOk()');
        $('#FrmTipoIndex select[id=CoGrupo]').removeAttr('onclick').attr('onclick', 'javascript: ' + tipo.nameSpace + 'paramOk()');

        tipo.paramOk();

    };
      


}(window.tipo = window.tipo || {}, jQuery));



//Mozo.MaestroAdmin.tipo.init();
//Mozo.MaestroAdmin.tipo.init