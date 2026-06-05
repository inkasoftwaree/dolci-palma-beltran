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
    public class ParteService : IParteService
    {
        private readonly IUnitOfWorkParte _unitOfWork;

        public ParteService(IUnitOfWorkParte unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ParteModel> GetAll(ParteModel c)
        {
            var result = _unitOfWork.GetAll(ParteMapper.Map(c));
            return result.Select(ParteMapper.Map);
        }

        public ParteModel GetById(ParteModel c)
        {
            var result = _unitOfWork.GetById(ParteMapper.Map(c));
            return ParteMapper.Map(result);
        }

        public int Insert(ParteModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(ParteMapper.Map(c));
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

        public int Delete(ParteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(ParteMapper.Map(c));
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

        public int Update(ParteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(ParteMapper.Map(c));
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

    }
}