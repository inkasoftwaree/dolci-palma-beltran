using Mozo.Comun.Data;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPersona
    {



        public IEnumerable<PersonaEntity> GetAll(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoTipoPersona", c.CoTipoPersona)
                };
            try
            {
                IEnumerable<PersonaEntity> r = this.ExecuteReader<PersonaEntity>(
                "USP_PERSONA_SELALL"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public PersonaEntity GetById(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoPersona", c.CoPersona)
                };
            try
            {
                PersonaEntity i = this.ExecuteReaderOne<PersonaEntity>(
                "USP_PERSONA_SELBYID"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public ArchivoEntity GetByIdArchivo(PersonaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoPersona", c.CoPersona)
                };
            try
            {
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_PERSONA_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





    }
}