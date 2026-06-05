using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppLogin.Interface.Service
{
    public interface IPaginaService
    {

        IEnumerable<PaginaModel> GetAllPagina(PaginaModel c);
        IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c);
        IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c);
        IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c);

    }
}
