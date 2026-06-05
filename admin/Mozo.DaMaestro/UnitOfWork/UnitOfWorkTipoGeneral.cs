using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkTipoGeneral
    {

        public IEnumerable<TipoGeneralEntity> GetAllActivo(TipoGeneralEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
            
                IEnumerable<TipoGeneralEntity> r = this.ExecuteReader<TipoGeneralEntity>(
                "USP_TIPOGENERAL_SELALLACTIVO"
                , ref parm
                );
                return r;
           
        }
        public IEnumerable<TipoGeneralEntity> GetAllActivoByModulo(TipoGeneralEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoModulo", c.CoModulo),
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
           
                IEnumerable<TipoGeneralEntity> r = this.ExecuteReader<TipoGeneralEntity>(
                "USP_TIPOGENERAL_SELALLACTIVOBYMODULO"
                , ref parm
                );
                return r;
           
        }

        //TipoGeneralEntity GetById(TipoGeneralEntity c);
        //TipoGeneralEntity GetByIdModulo(TipoGeneralEntity c);

        public TipoGeneralEntity GetById(TipoGeneralEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoTipo", c.CoTipo)
                };
           
                TipoGeneralEntity i = this.ExecuteReaderOne<TipoGeneralEntity>(
                "USP_TIPOGENERAL_SELBYID"
                , ref parm
                );
                return i;
           
        }

        public TipoGeneralEntity GetByIdModulo(TipoGeneralEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoModulo", c.CoModulo),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoTipo", c.CoTipo)
                };
           
                TipoGeneralEntity i = this.ExecuteReaderOne<TipoGeneralEntity>(
                "USP_TIPOGENERAL_SELBYIDMODULO"
                , ref parm
                );
                return i;
           
        }

    }


}