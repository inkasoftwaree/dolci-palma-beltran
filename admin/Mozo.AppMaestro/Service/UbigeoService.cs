using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.Model;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppMaestro.Service
{
    public class UbigeoService : IUbigeoService
    {
        private IUnitOfWorkUbigeo _unitOfWork;

        public UbigeoService(IUnitOfWorkUbigeo unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public UbigeoModel GetById(UbigeoModel c)
        {
            var result = _unitOfWork.GetById(UbigeoMapper.Map(c));
            return UbigeoMapper.Map(result);
        }


        public IEnumerable<UbigeoModel> GetAllDepartamento(UbigeoModel c)
        {
            var result = _unitOfWork.GetAllDepartamento(UbigeoMapper.Map(c));
            result= result.OrderBy(s => s.NoDepartamento);
            return result.Select(UbigeoMapper.Map);
        }


        public IEnumerable<UbigeoModel> GetAllProvincia(UbigeoModel c)
        {
            var result = _unitOfWork.GetAllProvincia(UbigeoMapper.Map(c));
            result = result.OrderBy(s => s.NoProvincia);
            return result.Select(UbigeoMapper.Map);
        }

        public IEnumerable<UbigeoModel> GetAllDistrito(UbigeoModel c)
        {
            var result = _unitOfWork.GetAllDistrito(UbigeoMapper.Map(c));
            result = result.OrderBy(s => s.NoDistrito);
            return result.Select(UbigeoMapper.Map);
        }


    }
}