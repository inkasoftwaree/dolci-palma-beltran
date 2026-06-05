
(function (login, $, undefined) {
    login.nameSpace = 'login.';

    login.enterOkay2 = function (e) {
        let code = e.keyCode || e.which;
        if (code === 13) {
            e.preventDefault();
            login.enterOkay();
        }
    };





    login.enterOkay = function () {
        //
       
        if ($("#FrmLogin").valid()) {
            KTUtil.btnWait(KTUtil.getById('BtnIngresar'), 'spinner spinner-right spinner-white pr-15', "Espere por favor");
            //let data = $("#FrmLogin").ToJson();
            //$(data).postX({
            //    url: 'Maestro/TipoApi/InsertAndUpdate'
            //}).done(function (d) {
            //    if (d.success === true) {
            //        let Item = d.data;
            //        tipo.getById.call({ codigo: Item });
            //        tipo.getAll.call({ codigo: PaginaActiva('TblTipo') });
            //    }
            //});
            $('#FrmLogin').appendJson();
            $('#FrmLogin').submit();
        } 

        	//		swal.fire({
				//			text: "Credenciales incorrectas.",
				//			icon: "error",
				//			buttonsStyling: false,
				//			confirmButtonText: "Datos incorrectos!",
				//			confirmButtonClass: "btn font-weight-bold btn-light"
				//		}).then(function () {
				//			KTUtil.scrollTop();
				//		});

    };








    login.init = function () {
        debugger
        let valid = DefaultOptionValidate;
        valid.submitHandler = function (form) {
            form.submit();
        };

        $('#FrmLogin').validate(valid);
        $('#FrmLogin').unbind('click').on('click', '#BtnIngresar', login.enterOkay);
        $('#FrmLogin').unbind('keypress').on('keypress', '#NoClave', login.enterOkay2);

        //$('img').each(function () {
        //    $(this).loadImage();
        //});
        $('#ImgEmpresa').loadImage();
        //ImgEmpresa
    };



}(window.login = window.login || {}, jQuery));



//Mozo.MaestroAdmin.tipo.init();
//Mozo.MaestroAdmin.tipo.init