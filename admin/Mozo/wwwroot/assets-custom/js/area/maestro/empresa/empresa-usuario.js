$(function () {
    $('#FrmEmpresaGet button[id=BtnGrabaEmpresa]').unbind("click").on('click', insertAndUpdate);
});

insertAndUpdate = function () {
    if ($('#FrmEmpresaGet').valid()) {
        let data = $('#FrmEmpresaGet').ToJson();
        data.Archivo = $("#FrmEmpresaGet input[id=NoArchivo]").data('archivo');
        $(data).postX({
            url: 'Maestro/EmpresaApi/' + MZUtil.accion(data),
        }).done(function (item) {
            $('#ImgEmpresa' + item.CoEmpresa).updateImage({ url: 'Maestro/EmpresaApi/UpdateArchivo' });
            TabEmpresaCambia();
        });
    }
}






