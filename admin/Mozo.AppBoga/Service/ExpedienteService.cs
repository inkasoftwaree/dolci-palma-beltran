using Mozo.AppBoga.Interface.Service;
using Mozo.AppBoga.Mappers;
using Mozo.Model.Boga;
using Mozo.DaBoga.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.AppBoga.Service
{
    public class ExpedienteService : IExpedienteService
    {
        private readonly IUnitOfWorkExpediente _unitOfWork;

        public ExpedienteService(IUnitOfWorkExpediente unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ExpedienteModel> GetAll(ExpedienteModel c)
        {
            var result = _unitOfWork.GetAll(ExpedienteMapper.Map(c));
            return result.Select(ExpedienteMapper.Map);
        }

        public ExpedienteModel GetById(ExpedienteModel c)
        {
            var result = _unitOfWork.GetById(ExpedienteMapper.Map(c));
            return ExpedienteMapper.Map(result);
        }
        public ExpedienteModel GetByIdHead(ExpedienteModel c)
        {
            var result = _unitOfWork.GetByIdHead(ExpedienteMapper.Map(c));
            return ExpedienteMapper.Map(result);
        }
        public int Insert(ExpedienteModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(ExpedienteMapper.Map(c));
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

        public int Delete(ExpedienteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(ExpedienteMapper.Map(c));
                if (rows > 0)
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
            return rows;
        }

        public int Update(ExpedienteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(ExpedienteMapper.Map(c));
                if (rows > 0)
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
            return rows;
        }
        public int UpdateState(ExpedienteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(ExpedienteMapper.Map(c));
                if (rows > 0)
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
            return rows;
        }

        public int UpdateResponsable(ExpedienteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateResponsable(ExpedienteMapper.Map(c));
                if (rows > 0)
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
            return rows;
        }

        public int GetLastExpediente(ExpedienteModel c)
        {
            return _unitOfWork.GetLastExpediente(ExpedienteMapper.Map(c));
        }

    }
}