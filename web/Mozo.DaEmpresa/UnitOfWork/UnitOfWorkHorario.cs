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
    public partial class UnitOfWork : IUnitOfWorkHorario
    {
        public IEnumerable<HorarioEntity> GetAll(HorarioEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
                };
            try
            {
                var result = this.ExecuteReader<HorarioEntity>(
                "USP_HORARIO_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public HorarioEntity GetById(HorarioEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario )
            };
            try
            {
                var result = this.ExecuteReaderOne<HorarioEntity>(
                "USP_HORARIO_SELBYID"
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