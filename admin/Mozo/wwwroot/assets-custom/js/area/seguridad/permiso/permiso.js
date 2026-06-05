(function (permiso, $, undefined) {
    permiso.nameSpace = 'permiso.';

    permiso.init = function () {
        $("#FrmPermisoIndex button[id=BtnBuscaPermiso]").unbind("click").on('click', permiso.getAll);
        $("#BtnNuevoPermiso").unbind("click").on('click', permiso.getById);
    };

    //var WinAcceso = new WinX({
    //    Id:'Acceso',
    //    Titulo: 'Usuario',
    //    Tamano: Mozo.LargoModal.Grande,
    //    BotonGraba: { Funcion: 'GrabaPersona', Tab: "Tab1" },
    //    BotonExtra: [
    //        {
    //            Tipo: Mozo.TipoBoton.Graba, Id: "BtnGrabaPermiso", Funcion: "GrabaPermiso", Titulo: "Graba", Tab: "Tab2"
    //        }
    //    ]
    //});


    permiso.getAll = function () {
        let filter = $("#FrmPermisoIndex").ToJson($(this).ToJson());
        $(filter).getX({
            url: 'Seguridad/Permiso/GetAll', flLocal: true
        }).done(function (d) {
            $("#DivPermiso").html(d);
        }).always(function () {
            $('#DivPermiso > #TblPermiso').tablaFuncional({ funcion: permiso.nameSpace + 'getAll' });
            $({
                idContainer: 'DivPermiso', nameSpace: 'permiso',
                list:
                    [
                        { command: 'state', function: 'updateState' },
                        { command: 'delete', function: 'delete' }
                    ]
            }).confirm();
            $('#DivPermiso a[data-toggle="edit-permiso"]').unbind("click").on('click', permiso.getById);
            $('#DivPermiso .load-img-permiso-persona').loadImage();
        });
    };

    permiso.getById = function () {
        let filter = $("#FrmPermisoIndex").ToJson($(this).ToJson());
        $(filter).getX({
            url: 'Seguridad/Permiso/GetById', flLocal: true
        }).done(function (d) {
            var WinPermisoGet = new WinX({
                Id: 'PermisoGet',
                Titulo: 'Permiso',
                Tamano: Mozo.LargoModal.Grande,
                BotonGraba: {
                    Funcion: permiso.nameSpace + 'insertAndUpdate'
                }
            }).Muestra(d);
        }).always(function () {
            $('#FrmPermisoGet').validate(DefaultOptionValidate);
            permiso.loadModuloUsuario(filter);
        });
    };

    permiso.loadModuloUsuario = function (filter) {
        $(filter).getX({
            url: 'Seguridad/ModuloUsuario/Index', flLocal: true
        }).done(function (d) {
            $("#DivModuloUsuarioIndex").html(d);
        })
    };




    permiso.insertAndUpdate = function () {
        if ($("#FrmPermisoGet").valid()) {
            let data = $("#FrmPermisoGet").ToJson();
            $(data).postX({
                url: 'Seguridad/PermisoApi/' + MZUtil.accion(data)
            }).done(function (item) {
                    permiso.getById.call({ codigo: item });
                    permiso.getAll.call({ codigo: PaginaActiva('TblPermiso') });
            });
        }
    };


    permiso.updateState = function () {
        $($(this).get(0)).postX({
            url: 'Seguridad/PermisoApi/UpdateState'
        }).always(permiso.getAll);
    };



}(window.permiso = window.permiso || {}, jQuery));
