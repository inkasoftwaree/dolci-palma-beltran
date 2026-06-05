using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Mappers
{
    public static class ClienteMapper
    {
        public static ClienteEntity Map(ClienteModel dto)
        {
            return new ClienteEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoCliente = dto.CoCliente,
                NoCliente = dto.NoCliente,
                NoCargo = dto.NoCargo,
                TxOpinion = dto.TxOpinion,
                FlOpinion = dto.FlOpinion,
                CoEstReg = dto.CoEstReg,
                FeCre = dto.FeCre,
                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                }


            };
        }

        public static ClienteModel Map(ClienteEntity dto)
        {
            return new ClienteModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoCliente = dto.CoCliente,
                NoCliente = dto.NoCliente,
                NoCargo = dto.NoCargo,
                TxOpinion = dto.TxOpinion,
                FlOpinion = dto.FlOpinion,
                CoEstReg = dto.CoEstReg,
                FeCre = dto.FeCre,

                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                }


            };
        }


    }
}