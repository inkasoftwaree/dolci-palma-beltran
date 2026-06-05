using Mozo.Comun.Data;
using Mozo.Entity.Soporte;
using Mozo.DaSoporte.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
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
    public partial class UnitOfWork : IUnitOfWorkSeguimiento
    {
        public int Insert (SeguimientoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoSeguimiento", c.CoSeguimiento),
                 new Parameter("@CoSoporte", c.CoSoporte),
                 new Parameter("@FeIngreso", c.FeIngreso),
                 new Parameter("@TxSeguimiento", c.TxSeguimiento),
                 new Parameter("@TxSoporte", c.TxSoporte),
                 new Parameter("@NuDuracion", c.NuDuracion),
                 new Parameter("@CoTipoTiempo", c.CoTipoTiempo),
                 new Parameter("@CoUsuCre", c.CoUsuarioLogin)

            };
          
                int result = this.ExecuteScalar<int>(
                "SeguimientoAdd"
                , ref parm
                );
                return result;
          
        }

        public int Update(SeguimientoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoSeguimiento", c.CoSeguimiento),
                 new Parameter("@CoSoporte", c.CoSoporte),
                 new Parameter("@FeIngreso", c.FeIngreso),
                 new Parameter("@TxSeguimiento", c.TxSeguimiento),
                 new Parameter("@TxSoporte", c.TxSoporte),
                 new Parameter("@NuDuracion", c.NuDuracion),
                 new Parameter("@CoTipoTiempo", c.CoTipoTiempo),
                 new Parameter("@CoUsuMod", c.CoUsuarioLogin)

            };
            
                int result = this.ExecuteScalar<int>(
                "SeguimientoEdit"
                , ref parm
                );
                return result;
           
        }

        public int Delete(SeguimientoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoSeguimiento", c.CoSeguimiento),
                 new Parameter("@CoUsuMod", c.CoUsuarioLogin)

            };
          
                int result = this.ExecuteScalar<int>(
                "SeguimientoDel"
                , ref parm
                );
                return result;
          
        }

        public IEnumerable<SeguimientoEntity> GetAll(SeguimientoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoSoporte", c.CoSoporte)
                };
           
                IEnumerable<SeguimientoEntity> r = this.ExecuteReader<SeguimientoEntity>(
                "SeguimientoGetsXSoporte"
                , ref parm
                );
                return r;
           
        }

        public SeguimientoEntity GetById(SeguimientoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                  new Parameter("@CoSeguimiento", c.CoSeguimiento)
                };
           
                SeguimientoEntity i = this.ExecuteReaderOne<SeguimientoEntity>(
                "SeguimientoGet"
                , ref parm
                );
                return i;
           

        }
        public int UpdateArchivo(SeguimientoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoSeguimiento", c.CoSeguimiento),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                 new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "SeguimientoAddEditArchivo"
                , ref parm
                );
                return result;
            
        }

        public ArchivoEntity GetByIdArchivo(SeguimientoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoSeguimiento", c.CoSeguimiento)
                };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "SeguimientoGetArchivo"
                , ref parm
                );
                return i;
           
        }


    }

}