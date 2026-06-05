using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.AppLogin.Mappers
{
    public static class PermisoMapper
    {

        public static PermisoEntity Map(PermisoModel dto)
        {            
            return dto == null ? null : new PermisoEntity()
            {
                CoPermiso = dto.CoPermiso,               
                CoPersona = dto.CoPersona,
                NoUsuario = dto.NoUsuario,
                NoPersona = dto.NoPersona,
                NoEmpresa = dto.NoEmpresa,
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                FeNacimiento = dto.FeNacimiento,
                CoTipoDocumento = dto.CoTipoDocumento,
                NuDocumento = dto.NuDocumento,
                NoWeb = dto.NoWeb,
                NoDireccion = dto.NoDireccion,
                NoCodigoPostal = dto.NoCodigoPostal,
                NoClave = dto.NoClave,
                FeCaduca = dto.FeCaduca.FechaBd(),
                FeAlta = dto.FeAlta,

                NoCelular = dto.NoCelular,
                NoTelefono = dto.NoTelefono,
                NoCorreoClave = dto.NoCorreoClave,


                NoClaveNuevo = dto.NoClaveNuevo,

                FlRegistraIngreso = dto.FlRegistraIngreso,
                CoIngreso = dto.CoIngreso,

            }.SetValueDefault(dto);
        }

        public static PermisoModel Map(PermisoEntity dto)
        {         
            return dto == null ? null : new PermisoModel()
            {
                CoPermiso = dto.CoPermiso,
                CoPersona = dto.CoPersona,
                NoPersona = dto.NoPersona,
                
                NoApellidoP = dto.NoApellidoP,
                NoApellidoM = dto.NoApellidoM,
                
                CoTipoDocumento = dto.CoTipoDocumento,
                NuDocumento = dto.NuDocumento,
                FeNacimiento = dto.FeNacimiento,
                NoEmpresa = dto.NoEmpresa,
                NoWeb = dto.NoWeb,
                NoDireccion = dto.NoDireccion,
                NoCodigoPostal = dto.NoCodigoPostal,
                NoUsuario = dto.NoUsuario,
                NoClave = dto.NoClave,
                FeAlta = dto.FeAlta,
                FeCaduca = dto.FeCaduca,
               
                NoCelular = dto.NoCelular,
                NoTelefono = dto.NoTelefono,
                NoCorreoClave = dto.NoCorreoClave,
                NoClaveNuevo = dto.NoClaveNuevo,


                FlRegistraIngreso = dto.FlRegistraIngreso,
                CoIngreso = dto.CoIngreso,
               

            }.SetValueDefault(dto);
        }



    }
}
