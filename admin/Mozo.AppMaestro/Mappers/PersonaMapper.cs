using Mozo.Comun.Helper.Global;
using Mozo.Entity;
using Mozo.Entity.Maestro;
using Mozo.Model;
using Mozo.Model.Maestro;

namespace Mozo.AppMaestro.Mappers
{
    public static class PersonaMapper
    {

        public static PersonaEntity Map(PersonaModel dto)
        {          
            return dto == null ? null : new PersonaEntity()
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
                NoRubro = dto.NoRubro,
                NoProfesion = dto.NoProfesion,
                NoCargo = dto.NoCargo,

                CoModulo = dto.CoModulo,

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


                Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                {
                    BlArchivo = dto.Archivo.BlArchivo,
                    NoArchivo = dto.Archivo.NoArchivo,
                    NoExtension = dto.Archivo.NoExtension,
                },

            }.SetValueDefault(dto);
        }

        public static PersonaModel Map(PersonaEntity dto)
        {           
            return dto == null ? null : new PersonaModel()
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
