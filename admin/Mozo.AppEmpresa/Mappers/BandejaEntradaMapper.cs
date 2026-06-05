using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
namespace Mozo.AppEmpresa.Mappers
{
    public static class BandejaEntradaMapper
    {
        public static BandejaEntradaEntity Map(BandejaEntradaModel dto)
        {
            return new BandejaEntradaEntity()
            {
                CoBandejaEntrada = dto.CoBandejaEntrada,
                NoPersona = dto.NoPersona,
                NoEmail = dto.NoEmail,
                NoTelefono = dto.NoTelefono,
                NoAsunto = dto.NoAsunto,
                NoMensaje = dto.NoMensaje,
                NoEtiqueta = dto.NoEtiqueta,

                CoEtiqueta = dto.CoEtiqueta,
                FlFavorito = dto.FlFavorito,

                CoServicio = dto.CoServicio,
                NoServicioPadre = dto.NoServicioPadre,
                NoServicio = dto.NoServicio,

            }.SetValueDefault(dto);
        }

        public static BandejaEntradaModel Map(BandejaEntradaEntity dto)
        {
            return dto == null ? null : new BandejaEntradaModel()
            {              
                CoBandejaEntrada = dto.CoBandejaEntrada,
                NoPersona = dto.NoPersona,
                NoEmail = dto.NoEmail,
                NoTelefono = dto.NoTelefono,
                NoAsunto = dto.NoAsunto,
                NoMensaje = dto.NoMensaje,
                NoEtiqueta = dto.NoEtiqueta,

                CoServicio = dto.CoServicio,
                NoServicioPadre = dto.NoServicioPadre,
                NoServicio = dto.NoServicio,


                CoEtiqueta = dto.CoEtiqueta,
                FlFavorito = dto.FlFavorito,
               

                //*Begin Login*//
                CoEmpresa = dto.CoEmpresa,
                CoUsuarioLogin = dto.CoUsuarioLogin,
                CoEstReg = dto.CoEstReg,
                FlSitReg = dto.FlSitReg,
                //*End Login*//
                FeCre = dto.FeCre,

            }.SetValueDefault(dto);
        }


    }
}