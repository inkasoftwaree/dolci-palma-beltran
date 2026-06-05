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
    public class PerfilPrivilegioService : IPerfilPrivilegioService
    {
        private IUnitOfWorkPerfilPrivilegio _unitOfWork;

        public PerfilPrivilegioService(IUnitOfWorkPerfilPrivilegio unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(PerfilPrivilegioModel c)
        {
            if (c.CoPaginaPadre == null) { c.CoPaginaPadre = 0; }
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PerfilPrivilegioMapper.Map(c));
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



        public int Delete(PerfilPrivilegioModel c)
        {

            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Delete(PerfilPrivilegioMapper.Map(c));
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


        public IEnumerable<PerfilPrivilegioModel> GetAll(PerfilPrivilegioModel c)
        {
            var result = _unitOfWork.GetAll(PerfilPrivilegioMapper.Map(c));
            return result.Select(PerfilPrivilegioMapper.Map);
        }



    }
}