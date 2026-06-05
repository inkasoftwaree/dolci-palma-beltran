using Mozo.AppSeguridad.Interface.Service;
using Mozo.AppSeguridad.Mappers;
using Mozo.Model.Seguridad;
using Mozo.DaSeguridad.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppSeguridad.Service
{
    public class PermisoExternalService : IPermisoExternalService
    {
        private IUnitOfWorkPermisoExternal _unitOfWork;

        public PermisoExternalService(IUnitOfWorkPermisoExternal unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(PermisoModel Permiso, ModuloUsuarioModel ModuloUsuario)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PermisoMapper.Map(Permiso), ModuloUsuarioMapper.Map(ModuloUsuario));
                if (result > 0)
                {
                    _unitOfWork.Commit();
                }
                else
                {
                    _unitOfWork.Rollback();
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback();
                throw ex;
            }
            return result;
        }
 




    }

}