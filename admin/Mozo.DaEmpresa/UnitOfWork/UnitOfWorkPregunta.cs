using Mozo.Comun.Data;
using Mozo.Entity.Empresa;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPregunta
    {
        public int Insert(PreguntaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPregunta", c.CoPregunta ),
                 new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoPregunta", c.NoPregunta ),
                new Parameter("@NoRespuesta", c.NoRespuesta ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            
                var result = this.ExecuteScalar<int>(
                "USP_PREGUNTA_INSERT"
                , ref parm
                );
                return result;
           
        }

        public int Update(PreguntaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPregunta", c.CoPregunta ),
                 new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoPregunta", c.NoPregunta ),
                new Parameter("@NoRespuesta", c.NoRespuesta ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_PREGUNTA_UPDATE"
                , ref parm
                );
                return result;
            
        }

        public int Delete(PreguntaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoPregunta", c.CoPregunta ),
                    new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                    };
           
                var result = this.ExecuteScalar<int>(
                "USP_PREGUNTA_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<PreguntaEntity> GetAll(PreguntaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa )
                };
           
                var result = this.ExecuteReader<PreguntaEntity>(
                "USP_PREGUNTA_SELALL"
                , ref parm
                );
                return result;
           
        }

        public PreguntaEntity GetById(PreguntaEntity c)
        {
            var parm = new Parameter[] {
                    new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoPregunta", c.CoPregunta )
                    };
          
                var result = this.ExecuteReaderOne<PreguntaEntity>(
                "USP_PREGUNTA_SELBYID"
                , ref parm
                );
                return result;
           
        }

    }
}