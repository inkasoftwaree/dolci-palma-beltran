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

    public class PerfilService : IPerfilService
    {
        private IUnitOfWorkPerfil _unitOfWork;

        public PerfilService(IUnitOfWorkPerfil unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(PerfilModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PerfilMapper.Map(c));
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

        public int Update(PerfilModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Update(PerfilMapper.Map(c));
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

        public int UpdateState(PerfilModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateState(PerfilMapper.Map(c));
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

        public int Delete(PerfilModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Delete(PerfilMapper.Map(c));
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

        public IEnumerable<PerfilModel> GetAll(PerfilModel c)
        {
            var result = _unitOfWork.GetAll(PerfilMapper.Map(c));
            return result.Select(PerfilMapper.Map);
        }

        public IEnumerable<PerfilModel> GetAllActivo(PerfilModel c)
        {
            var result = _unitOfWork.GetAllActivo(PerfilMapper.Map(c));
            return result.Select(PerfilMapper.Map);
        }
        public PerfilModel GetById(PerfilModel c)
        {
            var result = _unitOfWork.GetById(PerfilMapper.Map(c));
            return PerfilMapper.Map(result);
        }






    }
}