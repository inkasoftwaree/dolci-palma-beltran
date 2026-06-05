using Mozo.Comun.Data;
using Mozo.Entity.Soporte;
using Mozo.DaSoporte.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.DaSoporte.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkReporte
    {
        public IEnumerable<SoporteEntity> GetAllXls(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoSubClasificacion", c.CoSubClasificacion),                
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista),
                 new Parameter("@CoArea", c.CoArea),
                 new Parameter("@QtDia", c.QtDia),

            };
         
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptXlsReporte"
                , ref parm
                );
                return r;
           
        }
    
    }
}