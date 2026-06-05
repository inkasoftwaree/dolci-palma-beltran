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
    public partial class UnitOfWork : IUnitOfWorkExpediente
    {
        public int Insert(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoMateria", c.CoMateria ),
                  new Parameter("@CoSubMateria", c.CoSubMateria ),
                new Parameter("@NuExpediente", c.NuExpediente ),
                new Parameter("@NuAnno", c.NuAnno ),
                new Parameter("@FeExpediente", c.FeExpediente ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoEstado", c.CoEstado ),
                new Parameter("@CoArea", c.CoArea ),
                new Parameter("@CoResponsable", c.CoResponsable ),
                new Parameter("@FlVisualiza", c.FlVisualiza ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
          
                var result = this.ExecuteScalar<int>(
                "USP_EXPEDIENTE_INSERT"
                , ref parm
                );
                return result;
          
        }

        public int Update(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoMateria", c.CoMateria ),
                new Parameter("@CoSubMateria", c.CoSubMateria ),
                new Parameter("@NuExpediente", c.NuExpediente ),
                new Parameter("@NuAnno", c.NuAnno ),
                new Parameter("@FeExpediente", c.FeExpediente ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoEstado", c.CoEstado ),
                new Parameter("@CoArea", c.CoArea ),
                new Parameter("@CoResponsable", c.CoResponsable ),
                new Parameter("@FlVisualiza", c.FlVisualiza ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
            
                var result = this.ExecuteScalar<int>(
                "USP_EXPEDIENTE_UPDATE"
                , ref parm
                );
                return result;
           
        }
        public int UpdateState(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoExpediente", c.CoExpediente),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_EXPEDIENTE_UPDATESTATE"
                , ref parm
                );
                return result;
           
        }

        public int UpdateResponsable(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoArea", c.CoArea ),
                new Parameter("@CoResponsable", c.CoResponsable ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_EXPEDIENTE_UPDATERESPONSABLE"
                , ref parm
                );
                return result;
           
        }

        public int Delete(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
            
                var result = this.ExecuteScalar<int>(
                "USP_EXPEDIENTE_DELETEBYID"
                , ref parm
                );
                return result;
          
        }

        public IEnumerable<ExpedienteEntity> GetAll(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
             new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            
                var result = this.ExecuteReader<ExpedienteEntity>(
                "USP_EXPEDIENTE_SELALL"
                , ref parm
                );
                return result;
           
        }

        public ExpedienteEntity GetById(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente )
            };
           
                var result = this.ExecuteReaderOne<ExpedienteEntity>(
                "USP_EXPEDIENTE_SELBYID"
                , ref parm
                );
                return result;
           
        }


        public ExpedienteEntity GetByIdHead(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente )
            };
           
                var result = this.ExecuteReaderOne<ExpedienteEntity>(
                "USP_EXPEDIENTE_SELBYIDHEAD"
                , ref parm
                );
                return result;
         
        }

        //        @CoEmpresa Int,
        //@NuAnno Int
        public int GetLastExpediente(ExpedienteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@NuAnno", c.NuAnno )
            };
            
                var result = this.ExecuteScalar<int>(
                "USP_EXPEDIENTE_SELLASTEXPEDIENTE"
                , ref parm
                );
                return result;
            
        }



    }
}