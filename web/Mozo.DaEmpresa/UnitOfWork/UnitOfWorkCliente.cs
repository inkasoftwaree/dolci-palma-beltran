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
    public partial class UnitOfWork : IUnitOfWorkCliente
    {


        public IEnumerable<ClienteEntity> GetAll(ClienteEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            try
            {
                var result = this.ExecuteReader<ClienteEntity>(
                "USP_CLIENTE_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ClienteEntity GetById(ClienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCliente", c.CoCliente )
            };
            try
            {
                var result = this.ExecuteReaderOne<ClienteEntity>(
                "USP_CLIENTE_SELBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        public ArchivoEntity GetByIdArchivo(ClienteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoCliente", c.CoCliente)
            };
            try
            {
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_CLIENTE_SELBYIDARCHIVO"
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