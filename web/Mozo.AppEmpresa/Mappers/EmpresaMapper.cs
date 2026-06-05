using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;

namespace Mozo.AppEmpresa.Mappers
{
    public static class EmpresaMapper
    {

        public static EmpresaEntity Map(EmpresaModel dto)
        {
            return new EmpresaEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                NoEmpresa = dto.NoEmpresa,
                NoCorreo = dto.NoCorreo,
                NoVision = dto.NoVision,
                NoMision = dto.NoMision,
                TxQuienSoy = dto.TxQuienSoy,
                NoDireccion = dto.NoDireccion,
                CoUbigeo = dto.CoUbigeo,

                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,

                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,

                NoTelefono = dto.NoTelefono,
                NoCelular = dto.NoCelular,
                NoUrl = dto.NoUrl,
                NoUrlFacebook = dto.NoUrlFacebook,
                NoUrlTwitter = dto.NoUrlTwitter,
                NoUrlYoutube = dto.NoUrlYoutube,
                NoUrlLinkedLn = dto.NoUrlLinkedLn,
                CoEstReg = dto.CoEstReg,


                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                }




            };
        }

        public static EmpresaModel Map(EmpresaEntity dto)
        {
            return new EmpresaModel()
            {
                CoEmpresa = dto.CoEmpresa,
                NoEmpresa = dto.NoEmpresa,
                NoCorreo = dto.NoCorreo,
                NoVision = dto.NoVision,
                NoMision = dto.NoMision,
                TxQuienSoy = dto.TxQuienSoy,
                NoDireccion = dto.NoDireccion,
                CoUbigeo = dto.CoUbigeo,

                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,

                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,

                NoTelefono = dto.NoTelefono,
                NoCelular = dto.NoCelular,
                NoUrl = dto.NoUrl,
                NoUrlFacebook = dto.NoUrlFacebook,
                NoUrlTwitter = dto.NoUrlTwitter,
                NoUrlYoutube = dto.NoUrlYoutube,
                NoUrlLinkedLn = dto.NoUrlLinkedLn,
                CoEstReg = dto.CoEstReg,

                Archivo = dto.Archivo == null ? null : new ArchivoModel()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },



            };
        }

    }
}
