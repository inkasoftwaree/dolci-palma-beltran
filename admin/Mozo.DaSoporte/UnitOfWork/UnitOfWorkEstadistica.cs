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
    public partial class UnitOfWork : IUnitOfWorkEstadistica
    {
        public IEnumerable<SoporteEntity> GetAllQtDuracion(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
           
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXDuracion"
                , ref parm
                );
                return r;
           
        }

        public IEnumerable<SoporteEntity> GetAllQtClasificacion(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
           
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXClasificacion"
                , ref parm
                );
                return r;
           
        }
        public IEnumerable<SoporteEntity> GetAllQtArea(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
         
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXArea"
                , ref parm
                );
                return r;
           
        }

        public IEnumerable<SoporteEntity> GetAllQtEstado(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
         
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXEstado"
                , ref parm
                );
                return r;
           
        }

        public IEnumerable<SoporteEntity> GetAllQtTipoSoporte(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
          
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXTipoSoporte"
                , ref parm
                );
                return r;
           
        }

        public IEnumerable<SoporteEntity> GetAllQtDia(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
          
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXDia"
                , ref parm
                );
                return r;
          
        }

        public IEnumerable<SoporteEntity> GetAllQtProblema(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
           
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXProblema"
                , ref parm
                );
                return r;
         
        }
        public IEnumerable<SoporteEntity> GetAllQtProblemaNulo(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista)
            };
         
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "RptQtXProblemaNulo"
                , ref parm
                );
                return r;
          
        }

    }

  
}