using Mozo.Comun.Data;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkEmpresa
    {

        public IEnumerable<EmpresaEntity> GetAll(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                };
            try
            {
                IEnumerable<EmpresaEntity> r = this.ExecuteReader<EmpresaEntity>(
                "USP_EMPRESA_SELALL"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public EmpresaEntity GetById(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };
            try
            {
                EmpresaEntity i = this.ExecuteReaderOne<EmpresaEntity>(
                "USP_EMPRESA_SELBYID"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ArchivoEntity GetByIdArchivo(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };
            try
            {
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_EMPRESA_SELBYIDARCHIVO"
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