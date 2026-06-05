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
    public partial class UnitOfWork : IUnitOfWorkMovimiento
    {
        public int Insert(MovimientoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoMovimiento", c.CoMovimiento ),
                new Parameter("@CoAreaAnterior", c.CoAreaAnterior ),
                new Parameter("@CoResponsableAnterior", c.CoResponsableAnterior ),
                new Parameter("@CoAreaActual", c.CoAreaActual ),
                new Parameter("@CoResponsableActual", c.CoResponsableActual ),
                new Parameter("@FeMovimiento", c.FeMovimiento ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            
                var result = this.ExecuteScalar<int>(
                "USP_MOVIMIENTO_INSERT"
                , ref parm
                );
                return result;
          
        }

        public int Update(MovimientoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoMovimiento", c.CoMovimiento ),
                new Parameter("@CoAreaAnterior", c.CoAreaAnterior ),
                new Parameter("@CoResponsableAnterior", c.CoResponsableAnterior ),
                new Parameter("@CoAreaActual", c.CoAreaActual ),
                new Parameter("@CoResponsableActual", c.CoResponsableActual ),
                new Parameter("@FeMovimiento", c.FeMovimiento ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
          
                var result = this.ExecuteScalar<int>(
                "USP_MOVIMIENTO_UPDATE"
                , ref parm
                );
                return result;
           
        }

        public int Delete(MovimientoEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMovimiento", c.CoMovimiento ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_MOVIMIENTO_DELETEBYID"
                , ref parm
                );
                return result;
          
        }

        public IEnumerable<MovimientoEntity> GetAll(MovimientoEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
                };
           
                var result = this.ExecuteReader<MovimientoEntity>(
                "USP_MOVIMIENTO_SELALL"
                , ref parm
                );
                return result;
          
        }

        public MovimientoEntity GetById(MovimientoEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoMovimiento", c.CoMovimiento )
                };
          
                var result = this.ExecuteReaderOne<MovimientoEntity>(
                "USP_MOVIMIENTO_SELBYID"
                , ref parm
                );
                return result;
           
        }

    }
}