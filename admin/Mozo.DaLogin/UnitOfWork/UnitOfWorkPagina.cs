using Mozo.Comun.Data;
using Mozo.Entity.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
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
namespace Mozo.DaLogin.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPagina
    {
        public IEnumerable<PaginaEntity> GetAllPagina(PaginaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPersona", c.CoPersona)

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
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPersona", c.CoPersona)

        };
           
                IEnumerable<SubPaginaEntity> r = this.ExecuteReader<SubPaginaEntity>(
                "USP_SUBPAGINA_SELALL"
                , ref parm
                );
                return r;
           


        }

        public IEnumerable<PaginaFlotanteEntity> GetAllPaginaFlotante(PaginaFlotanteEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPersona", c.CoPersona)

        };
            
                IEnumerable<PaginaFlotanteEntity> r = this.ExecuteReader<PaginaFlotanteEntity>(
                "USP_PAGINAFLOTANTE_SELALL"
                , ref parm
                );
                return r;
           

        }



        public IEnumerable<ServicioWebEntity> GetAllServicioWeb(ServicioWebEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPersona", c.CoPersona)

        };
            IEnumerable<ServicioWebEntity> r = this.ExecuteReader<ServicioWebEntity>(
                "USP_SERVICIOWEB_SELALL"
                , ref parm
                );
                return r;
           

        }


    }
}