using Mozo.AppSeguridad.Interface.Service;
using Mozo.AppSeguridad.Mappers;
using Mozo.Model.Seguridad;
using Mozo.DaSeguridad.Interface.UnitOfWork;
using Mozo.Model.Seguridad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppSeguridad.Service
{
    public class PermisoService : IPermisoService
    {
        private IUnitOfWorkPermiso _unitOfWork;

        public PermisoService(IUnitOfWorkPermiso unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(PermisoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PermisoMapper.Map(c));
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
        public int Update(PermisoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Update(PermisoMapper.Map(c));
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
        public int UpdatePassword(PermisoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdatePassword(PermisoMapper.Map(c));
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
        public int UpdateState(PermisoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateState(PermisoMapper.Map(c));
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


        public IEnumerable<PermisoModel> GetAllActivo(PermisoModel c)
        {
            var result = _unitOfWork.GetAllActivo(PermisoMapper.Map(c));
            return result.Select(PermisoMapper.Map);
        }


        public PermisoModel GetById(PermisoModel c)
        {
            var result = _unitOfWork.GetById(PermisoMapper.Map(c));
            return PermisoMapper.Map(result);
        }

        public IEnumerable<PermisoModel> GetAll(PermisoModel c)
        {
            var result = _unitOfWork.GetAll(PermisoMapper.Map(c));
            return result.Select(PermisoMapper.Map);
        }




    }

}