using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPersona
    {
            public int Insert(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa",  c.CoEmpresa),
                new Parameter("@CoPersona",  c.CoPersona),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento),
                new Parameter("@NuDocumento", c.NuDocumento),
                new Parameter("@NoPersona", c.NoPersona),
                new Parameter("@NoApellidoP", c.NoApellidoP),
                new Parameter("@NoApellidoM", c.NoApellidoM),
                new Parameter("@FeNacimiento", c.FeNacimiento),
                new Parameter("@NoWeb", c.NoWeb),
                new Parameter("@NoDireccion", c.NoDireccion),
                new Parameter("@NoCodigoPostal", c.NoCodigoPostal),
                new Parameter("@CoRubro", c.CoRubro),
                new Parameter("@CoSexo", c.CoSexo),
                new Parameter("@CoEstadoCivil", c.CoEstadoCivil),
                new Parameter("@CoPersonaPadre", c.CoPersonaPadre),
                new Parameter("@FeAlta", c.FeAlta),
                new Parameter("@CoUbigeo", c.CoUbigeo),
                new Parameter("@NoTelefono", null),
                new Parameter("@NoCorreo", null),
                new Parameter("@CoArea", c.CoArea),
                new Parameter("@CoCargo", c.CoCargo),
                new Parameter("@CoProfesion", c.CoProfesion),
                new Parameter("@NoUrlFacebook ", c.NoUrlFacebook ),
                new Parameter("@NoUrlTwitter", c.NoUrlTwitter),
                new Parameter("@NoUrlYoutube", c.NoUrlYoutube),
                new Parameter("@NoUrlLinkedLn", c.NoUrlLinkedLn),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };          
          
                
                int result = this.ExecuteScalar<int>(
                "USP_PERSONA_INSERT"
                , ref parm
                );
                return result;
           

        }


        public int Update(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
            new Parameter("CoEmpresa",  c.CoEmpresa),
             new Parameter("CoPersona",   c.CoPersona),
            new Parameter("CoTipoDocumento",   c.CoTipoDocumento),
             new Parameter("NuDocumento",   c.NuDocumento),
             new Parameter("NoPersona",   c.NoPersona),
             new Parameter("NoApellidoP",   c.NoApellidoP),
             new Parameter("NoApellidoM",   c.NoApellidoM),
             new Parameter("FeNacimiento",   c.FeNacimiento),
            new Parameter("NoWeb",   c.NoWeb),
            new Parameter("NoDireccion",   c.NoDireccion),
             new Parameter("NoCodigoPostal",   c.NoCodigoPostal),
             new Parameter("CoRubro",   c.CoRubro),
            new Parameter("CoSexo",   c.CoSexo),
             new Parameter("CoEstadoCivil",   c.CoEstadoCivil),
            new Parameter("FeAlta",   c.FeAlta),
             new Parameter("CoUbigeo",   c.CoUbigeo),
            new Parameter("NoTelefono",   null),
             new Parameter("NoCorreo",  null),
            new Parameter("CoArea",   c.CoArea),

             new Parameter("@CoCargo", c.CoCargo),
             new Parameter("@CoProfesion", c.CoProfesion),
             new Parameter("@NoUrlFacebook ", c.NoUrlFacebook),
             new Parameter("@NoUrlTwitter", c.NoUrlTwitter),
             new Parameter("@NoUrlYoutube", c.NoUrlYoutube),
             new Parameter("@NoUrlLinkedLn", c.NoUrlLinkedLn),


             new Parameter("CoUsuMod",  c.CoUsuarioLogin),
            };

          
                int result = this.ExecuteScalar<int>(
                "USP_PERSONA_UPDATE"
                , ref parm
                );
                return result;
           

        }


        public int UpdateState(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoPersona", c.CoPersona),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

           
                int result = this.ExecuteScalar<int>(
                "USP_PERSONA_UPDATESTATE"
                , ref parm
                );
                return result;
           

        }


        public int Delete(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoPersona", c.CoPersona),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin )
            };

       
                int result = this.ExecuteScalar<int>(
                "USP_PERSONA_DELETE"
                , ref parm
                );
                return result;
           

        }


        public IEnumerable<PersonaEntity> GetAll(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoModulo",  c.CoModulo),
                 new Parameter("@CoTipoPersona", c.CoTipoPersona),
                 new Parameter("@NuDocumento", c.NoPersona),
                 new Parameter("@NoPersona", c.NoPersona),
                     new Parameter("@CoEstReg", c.CoEstReg)
                };
            
                IEnumerable<PersonaEntity> r = this.ExecuteReader<PersonaEntity>(
                "USP_PERSONA_SELALL"
                , ref parm
                );
                return r;
           

        }


        public IEnumerable<PersonaEntity> GetAllModal(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoModulo",  c.CoModulo),
                 new Parameter("@CoTipoPersona", c.CoTipoPersona),
                 new Parameter("@NuDocumento", c.NoPersona),
                 new Parameter("@NoPersona", c.NoPersona),
                     new Parameter("@CoEstReg", c.CoEstReg)
                };

            IEnumerable<PersonaEntity> r = this.ExecuteReader<PersonaEntity>(
            "USP_PERSONA_SELALLMODAL"
            , ref parm
            );
            return r;


        }

        public PersonaEntity GetById(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoPersona", c.CoPersona)
                };
           
                PersonaEntity i = this.ExecuteReaderOne<PersonaEntity>(
                "USP_PERSONA_SELBYID"
                , ref parm
                );
                return i;
           

        }

        public PersonaEntity GetRepeat(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoPersona", c.CoPersona),
                 new Parameter("@CoTipoDocumento", c.CoTipoDocumento),
                 new Parameter("@NuDocumento", c.NuDocumento)
             };
           
                PersonaEntity i = this.ExecuteReaderOne<PersonaEntity>(
                "USP_PERSONA_SELREPEAT"
                , ref parm
                );
                return i;
          

        }

        public IEnumerable<PersonaEntity> GetAllActivo(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoModulo",  c.CoModulo),
                 new Parameter("@CoTipoPersona", c.CoTipoPersona),
                   new Parameter("@NuDocumento", c.NuDocumento),
                     new Parameter("@NoPersona", c.NoPersona),
                      new Parameter("@CoPersona", c.CoPersona)
                };
          
                IEnumerable<PersonaEntity> r = this.ExecuteReader<PersonaEntity>(
                "USP_PERSONA_SELALLACTIVO"
                , ref parm
                );
                return r;
           

        }


        public int UpdateArchivo(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoPersona", c.CoPersona),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                 new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_PERSONA_UPDATEARCHIVO"
                , ref parm
                );
                return result;
          
        }


        public ArchivoEntity GetByIdArchivo(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoPersona", c.CoPersona)
                };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_PERSONA_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
           
        }





    }
}