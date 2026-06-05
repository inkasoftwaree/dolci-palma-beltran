using Mozo.Comun.Data;
using Mozo.Entity.Soporte;
using Mozo.DaSoporte.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
using Mozo.Entity.Maestro;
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
    public partial class UnitOfWork : IUnitOfWorkSoporte
    {
        public int Insert(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoSoporte", c.CoSoporte),
                 new Parameter("@FeIngreso", c.FeIngreso),
                 new Parameter("@TxProblema", c.TxProblema),
                 new Parameter("@TxSoporte", c.TxSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoUsuCre", c.CoUsuarioLogin),

                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoSubClasificacion", c.CoSubClasificacion),
                 new Parameter("@NoCcp", c.NoCcp),
                 new Parameter("@NuDuracion", c.NuDuracion),
                 new Parameter("@CoTipoTiempo", c.CoTipoTiempo),
                 new Parameter("@FeCorreoEnviado",  c.FeCorreoEnviado ),
                 new Parameter("@CoUbicacion", c.CoUbicacion),
                  new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoCliente", c.CoCliente),
                 new Parameter("@CoArea", c.CoArea),

                  new Parameter("@FeCierre", c.FeCierre),
                 new Parameter("@FeLimite", c.FeLimite ),
                 new Parameter("@NoEmail", c.NoEmail),
                 new Parameter("@NoDocumento", c.NoDocumento),
                 new Parameter("@NoRutaArchivo", c.NoRutaArchivo)

            };
         
                int result = this.ExecuteScalar<int>(
                "USP_SOPORTE_INSERT"
                , ref parm
                );
                return result;
           
        }
        public int Update(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoSoporte", c.CoSoporte),
                 new Parameter("@FeIngreso", c.FeIngreso ),
                 new Parameter("@TxProblema", c.TxProblema),
                 new Parameter("@TxSoporte", c.TxSoporte),
                 new Parameter("@CoEspecialista", c.CoEspecialista),
                 new Parameter("@CoTipoSoporte", c.CoTipoSoporte),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@CoUsuMod", c.CoUsuarioLogin),

                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoSubClasificacion", c.CoSubClasificacion),
                 new Parameter("@NoCcp", c.NoCcp),
                 new Parameter("@NuDuracion", c.NuDuracion),
                 new Parameter("@CoTipoTiempo", c.CoTipoTiempo),
                 new Parameter("@FeCorreoEnviado", c.FeCorreoEnviado ),
                 new Parameter("@CoUbicacion", c.CoUbicacion),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoCliente", c.CoCliente),
                 new Parameter("@CoArea", c.CoArea),

                 new Parameter("@FeCierre", c.FeCierre ),
                 new Parameter("@FeLimite", c.FeLimite ),
                 //new Parameter("@NoEmail", c.NoEmail),
                 new Parameter("@NoDocumento", c.NoDocumento),
                 new Parameter("@NoRutaArchivo", c.NoRutaArchivo)


            };
          
                int result = this.ExecuteScalar<int>(
                "USP_SOPORTE_UPDATE"
                , ref parm
                );
                return result;
            
        }

      

        public int Delete(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoSoporte", c.CoSoporte),     
                 new Parameter("@CoUsuMod", c.CoUsuarioLogin)

            };
          
                int result = this.ExecuteScalar<int>(
                "SoporteDel"
                , ref parm
                );
                return result;
          
        }
        public int CloseEmail(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoSoporte", c.CoSoporte)

            };
           
                int result = this.ExecuteScalar<int>(
                "CerraCorreo"
                , ref parm
                );
                return result;
           
        }
        public IEnumerable<SoporteEntity> GetAllOpen(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoGrupo", c.CoGrupo)
                };
          
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "SoporteGetsAbierta"
                , ref parm
                );
                return r;
           
        }
        public IEnumerable<SoporteEntity> GetAll(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@PageSize", c.PageSize),
                 new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@FeIngresoIni", c.FeIngresoIni),
                 new Parameter("@FeIngresoFin", c.FeIngresoFin),
                 new Parameter("@CoEspecialista", c.CoEspecialista),
                 new Parameter("@CoEstReg", c.CoEstReg),
                 new Parameter("@NoCcp", c.NoCcp),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoSoporte", c.CoSoporte),
                 new Parameter("@CoClasificacion", c.CoClasificacion),
                 new Parameter("@CoSubClasificacion", c.CoSubClasificacion)
            };
           
                IEnumerable<SoporteEntity> r = this.ExecuteReader<SoporteEntity>(
                "SoporteGets"
                , ref parm
                );
                return r;
           
        }
        public SoporteEntity GetByIdEmail(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                  new Parameter("@CoSoporte", c.CoSoporte)
                };
           
                SoporteEntity i = this.ExecuteReaderOne<SoporteEntity>(
                "RptEmail"
                , ref parm
                );
                return i;
           
        }
        public SoporteEntity GetById(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                  new Parameter("@CoSoporte", c.CoSoporte)
                };
           
                SoporteEntity i = this.ExecuteReaderOne<SoporteEntity>(
                "SoporteGet"
                , ref parm
                );
                return i;
           
        }    
        public int UpdateArchivo(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoSoporte", c.CoSoporte),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                 new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "SoporteAddEditArchivo"
                , ref parm
                );
                return result;
           
        }
        public ArchivoEntity GetByIdArchivo(SoporteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoSoporte", c.CoSoporte)
                };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "SoporteGetArchivo"
                , ref parm
                );
                return i;
            
        }


    }

}