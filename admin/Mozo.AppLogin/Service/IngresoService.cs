using Mozo.AppLogin.Interface.Service;
using Mozo.AppLogin.Mappers;
using Mozo.Model.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System;

namespace Mozo.AppLogin.Service
{
    public partial class IngresoService : IIngresoService
    {
        private IUnitOfWorkIngreso _unitOfWork;

        public IngresoService(IUnitOfWorkIngreso unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
     
        public int Update(IngresoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Update(IngresoMapper.Map(c));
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
       
        public IngresoModel GetByIdActive(IngresoModel c)
        {
            var result = _unitOfWork.GetByIdActive(IngresoMapper.Map(c));
            return IngresoMapper.Map(result);
        }

        public int UpdateReNewToken(IngresoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateReNewToken(IngresoMapper.Map(c));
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
                _unitOfWork.Rollback(); throw ex;
            }
            return result;
        }

        public int UpdateRevokeToken(IngresoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateRevokeToken(IngresoMapper.Map(c));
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
                _unitOfWork.Rollback(); throw ex;
            }
            return result;
        }


        public int UpdateCloseToken(IngresoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateCloseToken(IngresoMapper.Map(c));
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
                _unitOfWork.Rollback(); throw ex;
            }
            return result;
        }



    }
}