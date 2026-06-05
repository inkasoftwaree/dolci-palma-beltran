using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkTelCor
    {
        public int Insert(TelCorEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTelCor", c.CoTelCor),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@CoClasificacion", c.CoClasificacion ),
                new Parameter("@CoTipoTelCor", c.CoTipoTelCor ),
                 new Parameter("@NoTelCor", c.NoTelCor ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };

           
                int result = this.ExecuteScalar<int>(
                "USP_TELCOR_INSERT"
                , ref parm
                );
                return result;
          
        }

        public int Update(TelCorEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTelCor", c.CoTelCor),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@CoClasificacion", c.CoClasificacion ),
                new Parameter("@CoTipoTelCor", c.CoTipoTelCor ),
                 new Parameter("@NoTelCor", c.NoTelCor ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };


            int result = this.ExecuteScalar<int>(
            "USP_TELCOR_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(TelCorEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTelCor", c.CoTelCor),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };

            
                int result = this.ExecuteScalar<int>(
                "USP_TELCOR_DELETEBYID"
                , ref parm
                );
                return result;
            

        }

        public IEnumerable<TelCorEntity> GetAll(TelCorEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoPersona", c.CoPersona),
                 new Parameter("@CoClasificacion", c.CoClasificacion)
                };
           
                IEnumerable<TelCorEntity> r = this.ExecuteReader<TelCorEntity>(
                "USP_TELCOR_SELALL"
                , ref parm
                );
                return r;
           
        }

        public TelCorEntity GetById(TelCorEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoTelCor", c.CoTelCor)
                };
           
                TelCorEntity i = this.ExecuteReaderOne<TelCorEntity>(
                "USP_TELCOR_SELBYID"
                , ref parm
                );
                return i;
          
        }


    }
}