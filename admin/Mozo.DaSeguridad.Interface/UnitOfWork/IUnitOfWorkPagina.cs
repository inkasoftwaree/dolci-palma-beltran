using Mozo.Entity.Seguridad;
using System.Collections.Generic;

namespace Mozo.DaSeguridad.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPagina : IUnitOfWork
    {
        int Insert(PaginaEntity c);
        int Update(PaginaEntity c);
        int UpdateState(PaginaEntity c);
        int Delete(PaginaEntity c);
        PaginaEntity GetById(PaginaEntity c);



        IEnumerable<PaginaEntity> GetAllPagina(PaginaEntity c);
        IEnumerable<SubPaginaEntity> GetAllSubPagina(SubPaginaEntity c);
        IEnumerable<PaginaFlotanteEntity> GetAllPaginaFlotante(PaginaFlotanteEntity c);
        IEnumerable<ServicioWebEntity> GetAllServicioWeb(ServicioWebEntity c);




        IEnumerable<PaginaEntity> GetAllPaginaActivo(PaginaEntity c);
        IEnumerable<SubPaginaEntity> GetAllSubPaginaActivo(SubPaginaEntity c);
        IEnumerable<PaginaFlotanteEntity> GetAllPaginaFlotanteActivo(PaginaFlotanteEntity c);
        IEnumerable<ServicioWebEntity> GetAllServicioWebActivo(ServicioWebEntity c);




    }

}
