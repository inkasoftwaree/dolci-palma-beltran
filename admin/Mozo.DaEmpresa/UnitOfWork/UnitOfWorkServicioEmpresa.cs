using Mozo.Comun.Data;
using Mozo.Entity.Empresa;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkServicioEmpresa
    {
        public int Insert(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa ),
                new Parameter("@CoServicio", c.CoServicio ),
                new Parameter("@TxDescripcionServicio", c.TxDescripcionServicio ),
                 new Parameter("@FlMuestraImagen", c.FlMuestraImagen ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
          
                var result = this.ExecuteScalar<int>(
                "USP_SERVICIOEMPRESA_INSERT"
                , ref parm
                );
                return result;
           
        }

        public int Update(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa ),
            new Parameter("@CoServicio", c.CoServicio ),
            new Parameter("@TxDescripcionServicio", c.TxDescripcionServicio ),
                new Parameter("@FlMuestraImagen", c.FlMuestraImagen ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_SERVICIOEMPRESA_UPDATE"
                , ref parm
                );
                return result;
           
        }



        public int UpdateState(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_SERVICIOEMPRESA_UPDATESTATE"
                , ref parm
                );
                return result;
           
        }

        public int Delete(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
          
                var result = this.ExecuteScalar<int>(
                "USP_SERVICIOEMPRESA_DELETEBYID"
                , ref parm
                );
                return result;
         
        }

        public IEnumerable<ServicioEmpresaEntity> GetAll(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
             new Parameter("@CoEmpresa", c.CoEmpresa )
            };
           
                var result = this.ExecuteReader<ServicioEmpresaEntity>(
                "USP_SERVICIOEMPRESA_SELALL"
                , ref parm
                );
                return result;
           
        }

        public ServicioEmpresaEntity GetById(ServicioEmpresaEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa ),
                };
          
                var result = this.ExecuteReaderOne<ServicioEmpresaEntity>(
                "USP_SERVICIOEMPRESA_SELBYID"
                , ref parm
                );
                return result;
           
        }



        public int UpdateArchivo(ServicioEmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                 new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_SERVICIOEMPRESA_UPDATEARCHIVO"
                , ref parm
                );
                return result;
           
        }


        public ArchivoEntity GetByIdArchivo(ServicioEmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoServicioEmpresa", c.CoServicioEmpresa)
            };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_SERVICIOEMPRESA_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
            
        }





    }

}