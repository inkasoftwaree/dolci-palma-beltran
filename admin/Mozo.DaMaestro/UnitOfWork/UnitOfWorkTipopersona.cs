using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18-04-2020	Created
///</history>
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkTipoPersona
    {

        public int InsertAndUpdate(TipoPersonaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoModulo", c.CoModulo ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@CoTipoPersona", c.CoTipoPersona ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };
            
                var result = this.ExecuteScalar<int>(
                "USP_TIPOPERSONA_INSERTANDUPDATE"
                , ref parm
                );
                return result;
            
        }



        //public IEnumerable<TipoPersonaEntity> GetAll(TipoPersonaEntity c)
        //{
        //    var parm = new Parameter[] {
        //           new Parameter("@CoEmpresa", c.CoEmpresa ),
        //              new Parameter("@CoPersona", c.CoPersona )

        //            };
        //    try
        //    {
        //        var result = this.ExecuteReader<TipoPersonaEntity>(
        //        "USP_TIPOPERSONA_SELALL"
        //        , ref parm
        //        );
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}


        public IEnumerable<TipoPersonaEntity> GetAllByEmpresaActive(TipoPersonaEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@CoEmpresa", c.CoEmpresa ),
                      new Parameter("@CoPersona", c.CoPersona )

                    };
            
                var result = this.ExecuteReader<TipoPersonaEntity>(
                "USP_TIPOPERSONA_SELALLBYEMPRESAACTIVE"
                , ref parm
                );
                return result;
            
        }

        public IEnumerable<TipoPersonaEntity> GetAllByModuloActive(TipoPersonaEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoModulo", c.CoModulo ),
                      new Parameter("@CoPersona", c.CoPersona )

                    };

            var result = this.ExecuteReader<TipoPersonaEntity>(
            "USP_TIPOPERSONA_SELALLBYMODULOACTIVE"
            , ref parm
            );
            return result;

        }

        public IEnumerable<TipoPersonaEntity> GetAllByEmpresa(TipoPersonaEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            var result = this.ExecuteReader<TipoPersonaEntity>(
            "USP_TIPOPERSONA_SELALLBYEMPRESA"
            , ref parm
            );
            return result;
        }

        //public TipoPersonaEntity GetById(TipoPersonaEntity c)
        //{
        //    var parm = new Parameter[] {
        //        new Parameter("@CoPersona", c.CoPersona ),
        //        new Parameter("@CoTIpoPersona", c.CoTipoPersona ),
        //        new Parameter("@CoEmpresa", c.CoEmpresa ),
        //        };

        //        var result = this.ExecuteReaderOne<TipoPersonaEntity>(
        //        "USP_TIPOPERSONA_SELBYID_faltaimplementar"
        //        , ref parm
        //        );
        //        return result;

        //}


        //public IEnumerable<TipoPersonaEntity> GetAllEmpresaTipoPersona(TipoPersonaEntity c)
        //{
        //    var parm = new Parameter[] {
        //           new Parameter("@CoEmpresa", c.CoEmpresa )
        //    };
        //    try
        //    {
        //        var result = this.ExecuteReader<TipoPersonaEntity>(
        //        "USP_EMPRESA_TIPOPERSONA_SELALL"
        //        , ref parm
        //        );
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}




    }
}