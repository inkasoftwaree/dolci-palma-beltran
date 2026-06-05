using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Empresa;
using Mozo.Model;
using Mozo.Model.Empresa;
namespace Mozo.AppEmpresa.Mappers
{
    public static class ClienteMapper
    {
        public static ClienteEntity Map(ClienteModel dto)
        {
            return new ClienteEntity()
            {                
                CoCliente = dto.CoCliente,
                NoCliente = dto.NoCliente,
                NoCargo = dto.NoCargo,
                TxOpinion = dto.TxOpinion,
                FlOpinion = dto.FlOpinion,
              
                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },

              
            }.SetValueDefault(dto);
        }

        public static ClienteModel Map(ClienteEntity dto)
        {
            return dto == null ? null : new ClienteModel()
            {
                CoCliente = dto.CoCliente,
                NoCliente = dto.NoCliente,
                NoCargo = dto.NoCargo,
                TxOpinion = dto.TxOpinion,
                FlOpinion = dto.FlOpinion,               

                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },

                

            }.SetValueDefault(dto);
        }


    }
}