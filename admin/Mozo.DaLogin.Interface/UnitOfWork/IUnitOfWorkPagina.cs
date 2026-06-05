using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaLogin.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPagina : IUnitOfWork
    {

        IEnumerable<PaginaEntity> GetAllPagina(PaginaEntity c);
        IEnumerable<SubPaginaEntity> GetAllSubPagina(SubPaginaEntity c);
        IEnumerable<PaginaFlotanteEntity> GetAllPaginaFlotante(PaginaFlotanteEntity c);
        IEnumerable<ServicioWebEntity> GetAllServicioWeb(ServicioWebEntity c);


    }

}
