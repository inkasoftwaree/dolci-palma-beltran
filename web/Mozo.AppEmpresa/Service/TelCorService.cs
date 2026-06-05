using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppEmpresa.Service
{
    public class TelCorService : ITelCorService
    {
        private IUnitOfWorkTelCor _unitOfWork;

        public TelCorService(IUnitOfWorkTelCor unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IEnumerable<TelCorModel> GetAll(TelCorModel c)
        {
            var result = _unitOfWork.GetAll(TelCorMapper.Map(c));
            //result.OrderByDescending(s => s.NuOrden);
            return result.Select(TelCorMapper.Map);
        }

    }
}