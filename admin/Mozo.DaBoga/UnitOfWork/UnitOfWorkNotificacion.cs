using Mozo.Comun.Data;
using Mozo.Entity.Boga;
using Mozo.DaBoga.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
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
    public partial class UnitOfWork : IUnitOfWorkNotificacion
    {
        public int Insert(NotificacionEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoNotificacion", c.CoNotificacion ),
                new Parameter("@CoDocumento", c.CoDocumento ),
                new Parameter("@NuAnno", c.NuAnno ),
                new Parameter("@NuNotificacion", c.NuNotificacion ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@FeNotificacion", c.FeNotificacion ),
                new Parameter("@CoNotificado", c.CoNotificado ),
                new Parameter("@NoVinculo", c.NoVinculo ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
                          var result = this.ExecuteScalar<int>(
                "USP_NOTIFICACION_INSERT"
                , ref parm
                );
                return result;
          
        }

        public int Update(NotificacionEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoNotificacion", c.CoNotificacion),
                new Parameter("@CoDocumento", c.CoDocumento ),
                new Parameter("@NuAnno", c.NuAnno),
                new Parameter("@NuNotificacion", c.NuNotificacion),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@FeNotificacion", c.FeNotificacion ),
                new Parameter("@CoNotificado", c.CoNotificado ),
                new Parameter("@NoVinculo", c.NoVinculo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_NOTIFICACION_UPDATE"
                , ref parm
                );
                return result;
           
        }

        public int Delete(NotificacionEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoNotificacion", c.CoNotificacion ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
         
                var result = this.ExecuteScalar<int>(
                "USP_NOTIFICACION_DELETEBYID"
                , ref parm
                );
                return result;
          
        }

        public IEnumerable<NotificacionEntity> GetAll(NotificacionEntity c)
        {
            var parm = new Parameter[] {
             new Parameter("@CoEmpresa", c.CoEmpresa ),
               new Parameter("@CoExpediente", c.CoExpediente )
            };
           
                var result = this.ExecuteReader<NotificacionEntity>(
                "USP_NOTIFICACION_SELALL"
                , ref parm
                );
                return result;
           
        }

        public NotificacionEntity GetById(NotificacionEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoNotificacion", c.CoNotificacion ),
            };
           
                var result = this.ExecuteReaderOne<NotificacionEntity>(
                "USP_NOTIFICACION_SELBYID"
                , ref parm
                );
                return result;
          
        }


        public int UpdateArchivo(NotificacionEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoNotificacion", c.CoNotificacion),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
         
                int result = this.ExecuteScalar<int>(
                "USP_NOTIFICACION_UPDATEARCHIVO"
                , ref parm
                );
                return result;
           
        }


        public ArchivoEntity GetByIdArchivo(NotificacionEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoNotificacion", c.CoNotificacion)
            };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_NOTIFICACION_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
          
        }


        public int GetLastNotificacion(NotificacionEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@NuAnno", c.NuAnno )
            };
         
                var result = this.ExecuteScalar<int>(
                "USP_NOTIFICACION_SELLASTNOTIFICACION"
                , ref parm
                );
                return result;
          
        }


    }
}