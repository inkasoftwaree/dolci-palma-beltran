using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.Model.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppMaestro.Service
{
    public class TipoGeneralService : ITipoGeneralService
    {
        private IUnitOfWorkTipoGeneral _unitOfWork;

        public TipoGeneralService(IUnitOfWorkTipoGeneral unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<TipoGeneralModel> GetAllActivo(TipoGeneralModel c)
        {
            var result = _unitOfWork.GetAllActivo(TipoGeneralMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(TipoGeneralMapper.Map);
        }

        public IEnumerable<TipoGeneralModel> GetAllActivoByModulo(TipoGeneralModel c)
        {
            var result = _unitOfWork.GetAllActivoByModulo(TipoGeneralMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(TipoGeneralMapper.Map);
        }


        public TipoGeneralModel GetById(TipoGeneralModel c)
        {
            var result = _unitOfWork.GetById(TipoGeneralMapper.Map(c));
            return TipoGeneralMapper.Map(result);
        }
        public TipoGeneralModel GetByIdModulo(TipoGeneralModel c)
        {
            var result = _unitOfWork.GetByIdModulo(TipoGeneralMapper.Map(c));
            return TipoGeneralMapper.Map(result);
        }





    }
}