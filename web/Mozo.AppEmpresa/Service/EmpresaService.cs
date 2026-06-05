using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.AppEmpresa.Service
{
    public class EmpresaService : IEmpresaService
    {
        private IUnitOfWorkEmpresa _unitOfWork;

        public EmpresaService(IUnitOfWorkEmpresa unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<EmpresaModel> GetAll(EmpresaModel c)
        {
            var result = _unitOfWork.GetAll(EmpresaMapper.Map(c));
            result.OrderByDescending(s => s.NoEmpresa);
            return result.Select(EmpresaMapper.Map);
        }

        public EmpresaModel GetById(EmpresaModel c)
        {
            var result = _unitOfWork.GetById(EmpresaMapper.Map(c));
            return EmpresaMapper.Map(result);
        }

        public ArchivoModel GetByIdArchivo(EmpresaModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(EmpresaMapper.Map(c));
            return ArchivoMapper.Map(result);
        }

    }
}