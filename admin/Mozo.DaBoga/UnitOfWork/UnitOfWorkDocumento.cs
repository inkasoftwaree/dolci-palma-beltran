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
    public partial class UnitOfWork : IUnitOfWorkDocumento
    {
        public int Insert(DocumentoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoDocumento", c.CoDocumento ),
                new Parameter("@NuDocumento", c.NuDocumento ),
                new Parameter("@NuAnno", c.NuAnno ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@TxAsunto", c.TxAsunto ),
                new Parameter("@FeDocumento", c.FeDocumento ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_DOCUMENTO_INSERT"
                , ref parm
                );
                return result;
           
        }

        public int Update(DocumentoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoExpediente", c.CoExpediente ),
                new Parameter("@CoDocumento", c.CoDocumento ),
                new Parameter("@NuDocumento", c.NuDocumento ),
                new Parameter("@NuAnno", c.NuAnno ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@TxAsunto", c.TxAsunto ),
                new Parameter("@FeDocumento", c.FeDocumento ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_DOCUMENTO_UPDATE"
                , ref parm
                );
                return result;
           
        }



        public int UpdateState(DocumentoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoDocumento", c.CoDocumento),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_DOCUMENTO_UPDATESTATE"
                , ref parm
                );
                return result;
            
        }

        public int Delete(DocumentoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoDocumento", c.CoDocumento ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_DOCUMENTO_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<DocumentoEntity> GetAll(DocumentoEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoExpediente", c.CoExpediente )
                };
            
                var result = this.ExecuteReader<DocumentoEntity>(
                "USP_DOCUMENTO_SELALL"
                , ref parm
                );
                return result;
           
        }

        public DocumentoEntity GetById(DocumentoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoDocumento", c.CoDocumento )
                };
           
                var result = this.ExecuteReaderOne<DocumentoEntity>(
                "USP_DOCUMENTO_SELBYID"
                , ref parm
                );
                return result;
           
        }


        public int UpdateArchivo(DocumentoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoDocumento", c.CoDocumento),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_DOCUMENTO_UPDATEARCHIVO"
                , ref parm
                );
                return result;
            
        }


        public ArchivoEntity GetByIdArchivo(DocumentoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoDocumento", c.CoDocumento)
            };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_DOCUMENTO_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
           
        }


        //       @CoEmpresa Int,
        //   @CoTipoDocumento Int,
        //@NuAnno Int
        public int GetLastDocumento(DocumentoEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoTipoDocumento", c.CoTipoDocumento ),
                new Parameter("@NuAnno", c.NuAnno )
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_DOCUMENTO_SELLASTDOCUMENTO"
                , ref parm
                );
                return result;
          
        }




    }
}