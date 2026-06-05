using Mozo.BlEmpresa.Model;
using Mozo.Comun.Helper.Global;
using Mozo.DaEmpresa.Interface.Entity;

namespace Mozo.AppEmpresa.Mappers
{
    public static class PersonaMapper
    {

        public static PersonaEntity Map(PersonaModel dto)
        {
            if (dto == null) { return null; }
            return new PersonaEntity()
            {

                CoPersona = dto.CoPersona,
                CoTipoPersona = dto.CoTipoPersona,
                CoPersonaPadre = dto.CoPersonaPadre,
                CoTipoDocumento = dto.CoTipoDocumento,
                NoTipoDocumentoSigla = dto.NoTipoDocumentoSigla,
                NuDocumento = dto.NuDocumento,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                FeNacimiento = dto.FeNacimiento.FechaBd(),
                NoWeb = dto.NoWeb,
                NoDireccion = dto.NoDireccion,
                NoCodigoPostal = dto.NoCodigoPostal,
                CoProfesion = dto.CoProfesion,
                CoRubro = dto.CoRubro,
                CoArea = dto.CoArea,
                CoSexo = dto.CoSexo,
                CoEmpresa = dto.CoEmpresa,
                NoRubro = dto.NoRubro,
                NoProfesion = dto.NoProfesion,
                NoCargo = dto.NoCargo,



                NoArea = dto.NoArea,
                NoAreaSigla = dto.NoAreaSigla,
                CoEstadoCivil = dto.CoEstadoCivil,
                CoUbigeo = dto.CoUbigeo,
                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,


                //NoTelefono = dto.NoTelefono,
                //NoCorreo = dto.NoCorreo,
                FeAlta = dto.FeAlta.FechaBd(),


                CoCargo = dto.CoCargo,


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

        public static PersonaModel Map(PersonaEntity dto)
        {
            if (dto == null) { return null; }
            return new PersonaModel()
            {
                CoPersona = dto.CoPersona,
                CoTipoPersona = dto.CoTipoPersona,
                CoPersonaPadre = dto.CoPersonaPadre,
                CoTipoDocumento = dto.CoTipoDocumento,
                NoTipoDocumentoSigla = dto.NoTipoDocumentoSigla,
                NuDocumento = dto.NuDocumento,
                NoPersona = dto.NoPersona,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                FeNacimiento = dto.FeNacimiento,
                NoWeb = dto.NoWeb,
                NoDireccion = dto.NoDireccion,
                NoCodigoPostal = dto.NoCodigoPostal,
                CoRubro = dto.CoRubro,
                CoArea = dto.CoArea,
                CoSexo = dto.CoSexo,
                CoEmpresa = dto.CoEmpresa,
                CoProfesion = dto.CoProfesion,
                NoRubro = dto.NoRubro,
                NoArea = dto.NoArea,
                NoProfesion = dto.NoProfesion,
                NoCargo = dto.NoCargo,

                NoAreaSigla = dto.NoAreaSigla,
                CoEstadoCivil = dto.CoEstadoCivil,
                CoUbigeo = dto.CoUbigeo,
                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,
                //NoTelefono = dto.NoTelefono,
                //NoCorreo = dto.NoCorreo,
                FeAlta = dto.FeAlta,



                CoCargo = dto.CoCargo,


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
                }

            };
        }

    }
}
