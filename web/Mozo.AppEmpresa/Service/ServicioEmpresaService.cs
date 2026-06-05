using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Service
{
    public class ServicioEmpresaService : IServicioEmpresaService
    {
        private readonly IUnitOfWorkServicioEmpresa _unitOfWork;

        public ServicioEmpresaService(IUnitOfWorkServicioEmpresa unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ServicioEmpresaModel> GetAll(ServicioEmpresaModel c)
        {
            var result = _unitOfWork.GetAll(ServicioEmpresaMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden).OrderBy(y => y.NuSubOrden);
            return result.Select(ServicioEmpresaMapper.Map);
        }

        public IEnumerable<ServicioEmpresaModel> GetAllList(ServicioEmpresaModel c)
        {
            var result = _unitOfWork.GetAllList(ServicioEmpresaMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden).OrderBy(y => y.NuSubOrden);
            return result.Select(ServicioEmpresaMapper.Map);
        }

        public ServicioEmpresaModel GetById(ServicioEmpresaModel c)
        {
            var result = _unitOfWork.GetById(ServicioEmpresaMapper.Map(c));
            return ServicioEmpresaMapper.Map(result);
        }



        public ArchivoModel GetByIdArchivo(ServicioEmpresaModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(ServicioEmpresaMapper.Map(c));
            return ArchivoMapper.Map(result);
        }


    }
}