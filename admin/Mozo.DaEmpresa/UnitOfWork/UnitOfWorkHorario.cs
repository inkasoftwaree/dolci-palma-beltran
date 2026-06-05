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
    public partial class UnitOfWork : IUnitOfWorkHorario
    {
        public int Insert(HorarioEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario ),
                new Parameter("@CoDia", c.CoDia ),
                new Parameter("@HoInicio", c.HoInicio ),
                new Parameter("@HoFinal", c.HoFinal ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            
                var result = this.ExecuteScalar<int>(
                "USP_HORARIO_INSERT"
                , ref parm
                );
                return result;
           
        }

        public int Update(HorarioEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario ),
                new Parameter("@CoDia", c.CoDia ),
                new Parameter("@HoInicio", c.HoInicio ),
                new Parameter("@HoFinal", c.HoFinal ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_HORARIO_UPDATE"
                , ref parm
                );
                return result;
           
        }

        public int Delete(HorarioEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_HORARIO_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<HorarioEntity> GetAll(HorarioEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
                };
           
                var result = this.ExecuteReader<HorarioEntity>(
                "USP_HORARIO_SELALL"
                , ref parm
                );
                return result;
           
        }

        public HorarioEntity GetById(HorarioEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario )
            };
           
                var result = this.ExecuteReaderOne<HorarioEntity>(
                "USP_HORARIO_SELBYID"
                , ref parm
                );
                return result;
            
        }

    }
}