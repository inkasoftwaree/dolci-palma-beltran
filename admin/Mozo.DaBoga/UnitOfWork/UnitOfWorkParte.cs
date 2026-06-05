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
    public partial class UnitOfWork : IUnitOfWorkParte
    {
        public int Insert(ParteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoParte", c.CoParte ),
                new Parameter("@CoTipoParte", c.CoTipoParte ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
              var result = this.ExecuteScalar<int>(
                "USP_PARTE_INSERT"
                , ref parm
                );
                return result;
           
        }

        public int Update(ParteEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoExpediente", c.CoExpediente ),
            new Parameter("@CoParte", c.CoParte ),
            new Parameter("@CoTipoParte", c.CoTipoParte ),
            new Parameter("@NuOrden", c.NuOrden ),
            new Parameter("@CoPersona", c.CoPersona ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
         
                var result = this.ExecuteScalar<int>(
                "USP_PARTE_UPDATE"
                , ref parm
                );
                return result;
            
        }

        public int Delete(ParteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoParte", c.CoParte ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
          
                var result = this.ExecuteScalar<int>(
                "USP_PARTE_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<ParteEntity> GetAll(ParteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoExpediente", c.CoExpediente )
                };
           
                var result = this.ExecuteReader<ParteEntity>(
                "USP_PARTE_SELALL"
                , ref parm
                );
                return result;          
        }

        public ParteEntity GetById(ParteEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoParte", c.CoParte )
                };
             var result = this.ExecuteReaderOne<ParteEntity>(
                "USP_PARTE_SELBYID"
                , ref parm
                );
                return result;           
        }

    }
}