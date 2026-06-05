using Mozo.Comun.Data;
using Mozo.Entity.Seguridad;
using Mozo.DaSeguridad.Interface.UnitOfWork;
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
namespace Mozo.DaSeguridad.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPagina
    {

        public int Insert(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
            new Parameter("@CoPagina",  c.CoPagina),
            new Parameter("@CoModulo",  c.CoModulo),
            new Parameter("@CoArea",  c.CoArea),
            new Parameter("@CoMenu",  c.CoMenu),
            new Parameter("@CoPaginaPadre",  c.CoPaginaPadre),
            new Parameter("@NoOpcion",  c.NoOpcion),
            new Parameter("@NuOrden",  c.NuOrden),
            new Parameter("@CoTipoPagina", c.CoTipoPagina),
            new Parameter("@TxDescripcion",  c.TxDescripcion),
            new Parameter("@NoParametro",  c.NoParametro),
            new Parameter("@NoControlador",  c.NoControlador),
            new Parameter("@NoAccion", c.NoAccion),
            new Parameter("@CoUsuCre",  c.CoUsuarioLogin)
            };
            int result = this.ExecuteScalar<int>(
            "PAGINA_ADD"
            , ref parm
            );
            return result;
        }
        public int Update(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo",  c.CoModulo),
            new Parameter("@CoArea",  c.CoArea),
            new Parameter("@CoPagina",  c.CoPagina),
            new Parameter("@CoMenu",  c.CoMenu),
            new Parameter("@CoPaginaPadre",  c.CoPaginaPadre),
            new Parameter("@NoOpcion",  c.NoOpcion),
            new Parameter("@NuOrden",  c.NuOrden),
            new Parameter("@CoTipoPagina", c.CoTipoPagina),
            new Parameter("@TxDescripcion",  c.TxDescripcion),
            new Parameter("@NoParametro",  c.NoParametro),
            new Parameter("@NoControlador", c.NoControlador),
            new Parameter("@NoAccion",  c.NoAccion),
            new Parameter("@CoUsuMod",  c.CoUsuarioLogin),
            };

                int result = this.ExecuteScalar<int>(
                "PAGINA_EDIT"
                , ref parm
                );
                return result;
           
        }
        public int UpdateState(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo",  c.CoModulo),
            new Parameter("@CoPagina",  c.CoPagina),
            new Parameter("@CoEstReg",  c.CoEstReg),
            new Parameter("@CoUsuMod",  c.CoUsuarioLogin),
            };

           
                int result = this.ExecuteScalar<int>(
                "PAGINA_EDIT_EST"
                , ref parm
                );
                return result;
           

        }
        public int Delete(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo",  c.CoModulo),
            new Parameter("@CoPagina",  c.CoPagina),
            new Parameter("@CoUsuEli",  c.CoUsuarioLogin),
            };

            int result = this.ExecuteScalar<int>(
                "PAGINA_DEL"
                , ref parm
                );
                return result;
           

        }



        public PaginaEntity GetById(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPagina", c.CoPagina)
                };
     
                PaginaEntity i = this.ExecuteReaderOne<PaginaEntity>(
                "USP_PAGINA_SELBYID"
                , ref parm
                );
                return i;
           
        }



        public IEnumerable<PaginaEntity> GetAllPagina(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 1)

        };
               IEnumerable<PaginaEntity> r = this.ExecuteReader<PaginaEntity>(
                "USP_PAGINA_SELALL"
                , ref parm
                );
                return r;
          

        }
        public IEnumerable<SubPaginaEntity> GetAllSubPagina(SubPaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 2)

        };
           
                IEnumerable<SubPaginaEntity> r = this.ExecuteReader<SubPaginaEntity>(
                "USP_PAGINA_SELALL"
                , ref parm
                );
                return r;
           
        }

        public IEnumerable<PaginaFlotanteEntity> GetAllPaginaFlotante(PaginaFlotanteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 3)

        };
               IEnumerable<PaginaFlotanteEntity> r = this.ExecuteReader<PaginaFlotanteEntity>(
                "USP_PAGINA_SELALL"
                , ref parm
                );
                return r;
           

        }



        public IEnumerable<ServicioWebEntity> GetAllServicioWeb(ServicioWebEntity c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 4)

        };
           
                IEnumerable<ServicioWebEntity> r = this.ExecuteReader<ServicioWebEntity>(
                "USP_PAGINA_SELALL"
                , ref parm
                );
                return r;
            

        }








        public IEnumerable<PaginaEntity> GetAllPaginaActivo(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 1)

        };
            
                IEnumerable<PaginaEntity> r = this.ExecuteReader<PaginaEntity>(
                "USP_PAGINA_SELALLACTIVO"
                , ref parm
                );
                return r;
           

        }
        public IEnumerable<SubPaginaEntity> GetAllSubPaginaActivo(SubPaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 2)

        };
            
                IEnumerable<SubPaginaEntity> r = this.ExecuteReader<SubPaginaEntity>(
                "USP_PAGINA_SELALLACTIVO"
                , ref parm
                );
                return r;
            

        }

        public IEnumerable<PaginaFlotanteEntity> GetAllPaginaFlotanteActivo(PaginaFlotanteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 3)

        };
            
                IEnumerable<PaginaFlotanteEntity> r = this.ExecuteReader<PaginaFlotanteEntity>(
                "USP_PAGINA_SELALLACTIVO"
                , ref parm
                );
                return r;
           

        }



        public IEnumerable<ServicioWebEntity> GetAllServicioWebActivo(ServicioWebEntity c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipoPagina", 4)

        };
           
                IEnumerable<ServicioWebEntity> r = this.ExecuteReader<ServicioWebEntity>(
                "USP_PAGINA_SELALLACTIVO"
                , ref parm
                );
                return r;
           

        }




    }
}