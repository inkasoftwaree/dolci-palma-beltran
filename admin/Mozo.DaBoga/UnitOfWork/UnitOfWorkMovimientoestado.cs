using Mozo.Comun.Data;
using Mozo.Entity.Boga;
using Mozo.DaBoga.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.DaBoga.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkMovimientoEstado
    {
        public int Insert(MovimientoEstadoEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoExpediente", c.CoExpediente ),
            new Parameter("@CoMovimientoEstado", c.CoMovimientoEstado ),
            new Parameter("@CoEstadoAnterior", c.CoEstadoAnterior ),
            new Parameter("@CoEstadoActual", c.CoEstadoActual ),
            new Parameter("@FeMovimientoEstado", c.FeMovimientoEstado ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_MOVIMIENTOESTADO_INSERT"
                , ref parm
                );
                return result;
            
        }

        public int Update(MovimientoEstadoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoMovimientoEstado", c.CoMovimientoEstado ),
                new Parameter("@CoEstadoAnterior", c.CoEstadoAnterior ),
                new Parameter("@CoEstadoActual", c.CoEstadoActual ),
                new Parameter("@FeMovimientoEstado", c.FeMovimientoEstado ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_MOVIMIENTOESTADO_UPDATE"
                , ref parm
                );
                return result;
           
        }

        public int Delete(MovimientoEstadoEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoMovimientoEstado", c.CoMovimientoEstado ),
            new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_MOVIMIENTOESTADO_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<MovimientoEstadoEntity> GetAll(MovimientoEstadoEntity c)
        {
            var parm = new Parameter[] {
             new Parameter("@CoEmpresa", c.CoEmpresa ),
             new Parameter("@CoExpediente", c.CoExpediente )
            };
          
                var result = this.ExecuteReader<MovimientoEstadoEntity>(
                "USP_MOVIMIENTOESTADO_SELALL"
                , ref parm
                );
                return result;
           
        }

        public MovimientoEstadoEntity GetById(MovimientoEstadoEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMovimientoEstado", c.CoMovimientoEstado )
                };
          
                var result = this.ExecuteReaderOne<MovimientoEstadoEntity>(
                "USP_MOVIMIENTOESTADO_SELBYID"
                , ref parm
                );
                return result;
          
        }

        public MovimientoEstadoEntity GetLast(MovimientoEstadoEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente )
                };
                          var result = this.ExecuteReaderOne<MovimientoEstadoEntity>(
                "USP_MOVIMIENTOESTADO_SELLAST"
                , ref parm
                );
                return result;
           
        }



    }
}