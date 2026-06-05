using Mozo.Model.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Mozo.AppLogin.Interface.Service;
using Mozo.AppLogin.Mappers;
using System;

namespace Mozo.AppLogin.Service
{
    public class PermisoService : IPermisoService
    {
        private IUnitOfWorkPermiso _unitOfWork;

        public PermisoService(IUnitOfWorkPermiso unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
       
        public PermisoModel GetByUser(PermisoModel c)
        {
            var result = _unitOfWork.GetByUser(PermisoMapper.Map(c));
            return PermisoMapper.Map(result);
        }
        public PermisoModel GetById(PermisoModel c)
        {
            var result = _unitOfWork.GetById(PermisoMapper.Map(c));
            return PermisoMapper.Map(result);
        }

    }

}