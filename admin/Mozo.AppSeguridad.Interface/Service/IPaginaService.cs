using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IPaginaService
    {
        int Insert(PaginaModel c);
        int Update(PaginaModel c);
        int UpdateState(PaginaModel c);
        int Delete(PaginaModel c);
        PaginaModel GetById(PaginaModel c);

        IEnumerable<PaginaModel> GetAllPagina(PaginaModel c);
        IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c);
        IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c);
        IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c);




        IEnumerable<PaginaModel> GetAllPaginaActivo(PaginaModel c);
        IEnumerable<SubPaginaModel> GetAllSubPaginaActivo(SubPaginaModel c);
        IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotanteActivo(PaginaFlotanteModel c);
        IEnumerable<ServicioWebModel> GetAllServicioWebActivo(ServicioWebModel c);

    }
}
