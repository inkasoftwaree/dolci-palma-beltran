using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppEmpresa.Service
{
    public class TipoService : ITipoService
    {
        private IUnitOfWorkTipo _unitOfWork;

        public TipoService(IUnitOfWorkTipo unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        public IEnumerable<TipoModel> GetAll(TipoModel c)
        {
            var result = _unitOfWork.GetAll(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(TipoMapper.Map);
        }
        public IEnumerable<TipoModel> GetAllHijo(TipoModel c)
        {
            var result = _unitOfWork.GetAllHijo(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden).ThenBy(s => s.NoTipo).ThenBy(s => s.NuSubOrden);
            return result.Select(TipoMapper.Map);
        }
        public IEnumerable<TipoModel> GetAllHijoXGrupo(TipoModel c)
        {
            var result = _unitOfWork.GetAllHijoXGrupo(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden).ThenBy(s => s.NoTipo).ThenBy(s => s.NuSubOrden);
            return result.Select(TipoMapper.Map);
        }
        public TipoModel GetById(TipoModel c)
        {
            var result = _unitOfWork.GetById(TipoMapper.Map(c));
            return TipoMapper.Map(result);
        }

    }
}