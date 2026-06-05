using Mozo.Model.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Mozo.AppLogin.Interface.Service;
using Mozo.AppLogin.Mappers;


namespace Mozo.AppLogin.Service
{
    public partial class PaginaService : IPaginaService
    {
        private IUnitOfWorkPagina _unitOfWork;

        public PaginaService(IUnitOfWorkPagina unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public PaginaService()
        {
        }

        public IEnumerable<PaginaModel> GetAllPagina(PaginaModel c)
        {
            var result = _unitOfWork.GetAllPagina(PaginaMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden);
            return result.Select(PaginaMapper.Map);
        }


        public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c)
        {
            var result = _unitOfWork.GetAllPaginaFlotante(PaginaFlotanteMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden);
            return result.Select(PaginaFlotanteMapper.Map);
        }


        public IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c)
        {
            var result = _unitOfWork.GetAllSubPagina(SubPaginaMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden);
            return result.Select(SubPaginaMapper.Map);
        }

        public IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c)
        {
            var result = _unitOfWork.GetAllServicioWeb(ServicioWebMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden);
            return result.Select(ServicioWebMapper.Map);
        }


    }
}