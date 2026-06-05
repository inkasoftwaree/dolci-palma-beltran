using Mozo.Comun.Data;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkTelCor
    {
        public IEnumerable<TelCorEntity> GetAll(TelCorEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoPersona", c.CoPersona),
                 new Parameter("@CoClasificacion", c.CoClasificacion)
                };
            try
            {
                IEnumerable<TelCorEntity> r = this.ExecuteReader<TelCorEntity>(
                "USP_TELCOR_SELALL"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}