using Mozo.Comun.Data;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkTipo
    {
        public IEnumerable<TipoEntity> GetAll(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALL"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<TipoEntity> GetAllHijo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALLHIJO"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public IEnumerable<TipoEntity> GetAllHijoXGrupo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALLHIJOXGRUPO"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public TipoEntity GetById(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoTipo", c.CoTipo)
                };
            try
            {
                TipoEntity i = this.ExecuteReaderOne<TipoEntity>(
                "USP_TIPO_SELBYID"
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