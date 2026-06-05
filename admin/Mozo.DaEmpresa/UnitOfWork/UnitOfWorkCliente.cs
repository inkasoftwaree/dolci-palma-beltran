using Mozo.Comun.Data;
using Mozo.Entity.Empresa;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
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
        public int Insert(ClienteEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoCliente", c.CoCliente ),
            new Parameter("@NoCliente", c.NoCliente ),
            new Parameter("@NoCargo", c.NoCargo ),
            new Parameter("@TxOpinion", c.TxOpinion ),
            new Parameter("@FlOpinion", c.FlOpinion ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            

                var result = this.ExecuteScalar<int>(
                "USP_CLIENTE_INSERT"
                , ref parm
                );
                return result;
           
        }

        public int Update(ClienteEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoCliente", c.CoCliente ),
            new Parameter("@NoCliente", c.NoCliente ),
            new Parameter("@NoCargo", c.NoCargo ),
            new Parameter("@TxOpinion", c.TxOpinion ),
            new Parameter("@FlOpinion", c.FlOpinion ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
           

                var result = this.ExecuteScalar<int>(
                "USP_CLIENTE_UPDATE"
                , ref parm
                );
                return result;
           
        }
        public int UpdateState(ClienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };
            
                var result = this.ExecuteScalar<int>(
                "USP_CLIENTE_UPDATESTATE"
                , ref parm
                );
                return result;
           
        }
        public int Delete(ClienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCliente", c.CoCliente ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_CLIENTE_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<ClienteEntity> GetAll(ClienteEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };
           
                var result = this.ExecuteReader<ClienteEntity>(
                "USP_CLIENTE_SELALL"
                , ref parm
                );
                return result;
            
        }

        public ClienteEntity GetById(ClienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCliente", c.CoCliente )
            };
           
                var result = this.ExecuteReaderOne<ClienteEntity>(
                "USP_CLIENTE_SELBYID"
                , ref parm
                );
                return result;
           
        }


        public int UpdateArchivo(ClienteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoCliente", c.CoCliente),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                 new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_CLIENTE_UPDATEARCHIVO"
                , ref parm
                );
                return result;
           
        }


        public ArchivoEntity GetByIdArchivo(ClienteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoCliente", c.CoCliente)
            };
          
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_CLIENTE_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
           
        }



    }
}