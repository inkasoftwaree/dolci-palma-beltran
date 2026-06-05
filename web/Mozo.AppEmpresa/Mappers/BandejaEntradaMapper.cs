using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.AppEmpresa.Mappers
{
    public static class BandejaEntradaMapper
    {
        public static BandejaEntradaEntity Map(BandejaEntradaModel dto)
        {
            return new BandejaEntradaEntity()
            {

                CoEmpresa = dto.CoEmpresa,
                CoBandejaEntrada = dto.CoBandejaEntrada,
                NoPersona = dto.NoPersona,
                NoEmail = dto.NoEmail,
                NoTelefono = dto.NoTelefono,
                NoAsunto = dto.NoAsunto,
                NoMensaje = dto.NoMensaje,
                NoEtiqueta = dto.NoEtiqueta,
                CoServicio = dto.CoServicio,
                CoEtiqueta = dto.CoEtiqueta,
                FlFavorito = dto.FlFavorito,
                CoEstReg = dto.CoEstReg,

                FeCre = dto.FeCre,
                FlSitReg = dto.FlSitReg,
            };
        }

        public static BandejaEntradaModel Map(BandejaEntradaEntity dto)
        {
            return new BandejaEntradaModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoBandejaEntrada = dto.CoBandejaEntrada,
                NoPersona = dto.NoPersona,
                NoEmail = dto.NoEmail,
                NoTelefono = dto.NoTelefono,
                NoAsunto = dto.NoAsunto,
                NoMensaje = dto.NoMensaje,
                NoEtiqueta = dto.NoEtiqueta,
                CoServicio = dto.CoServicio,
                CoEtiqueta = dto.CoEtiqueta,
                FlFavorito = dto.FlFavorito,
                CoEstReg = dto.CoEstReg,

                FeCre = dto.FeCre,
                FlSitReg = dto.FlSitReg,

            };
        }


    }
}