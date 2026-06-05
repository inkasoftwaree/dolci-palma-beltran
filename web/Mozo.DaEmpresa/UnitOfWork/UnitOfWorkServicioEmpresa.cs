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
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkServicioEmpresa
    {

        public IEnumerable<ServicioEmpresaEntity> GetAll(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
             new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            try
            {
                var result = this.ExecuteReader<ServicioEmpresaEntity>(
                "USP_SERVICIOEMPRESA_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public IEnumerable<ServicioEmpresaEntity> GetAllList(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
             new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            try
            {
                var result = this.ExecuteReader<ServicioEmpresaEntity>(
                "USP_SERVICIOEMPRESA_SELALLLIST"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ServicioEmpresaEntity GetById(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa ),
                };
            try
            {
                var result = this.ExecuteReaderOne<ServicioEmpresaEntity>(
                "USP_SERVICIOEMPRESA_SELBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public ArchivoEntity GetByIdArchivo(ServicioEmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa)
            };
            try
            {
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_SERVICIOEMPRESA_SELBYIDARCHIVO"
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