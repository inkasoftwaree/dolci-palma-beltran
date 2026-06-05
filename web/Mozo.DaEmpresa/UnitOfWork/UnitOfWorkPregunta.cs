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
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPregunta
    {

        public IEnumerable<PreguntaEntity> GetAll(PreguntaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa )
                };
            try
            {
                var result = this.ExecuteReader<PreguntaEntity>(
                "USP_PREGUNTA_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public PreguntaEntity GetById(PreguntaEntity c)
        {
            var parm = new Parameter[] {
                    new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoPregunta", c.CoPregunta )
                    };
            try
            {
                var result = this.ExecuteReaderOne<PreguntaEntity>(
                "USP_PREGUNTA_SELBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}