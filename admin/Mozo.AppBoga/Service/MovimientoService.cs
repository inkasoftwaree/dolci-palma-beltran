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
    public class MovimientoService : IMovimientoService
    {
        private readonly IUnitOfWorkMovimiento _unitOfWork;

        public MovimientoService(IUnitOfWorkMovimiento unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<MovimientoModel> GetAll(MovimientoModel c)
        {
            var result = _unitOfWork.GetAll(MovimientoMapper.Map(c));
            return result.Select(MovimientoMapper.Map);
        }

        public MovimientoModel GetById(MovimientoModel c)
        {
            var result = _unitOfWork.GetById(MovimientoMapper.Map(c));
            return MovimientoMapper.Map(result);
        }

        public int Insert(MovimientoModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(MovimientoMapper.Map(c));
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

        public int Delete(MovimientoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(MovimientoMapper.Map(c));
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

        public int Update(MovimientoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(MovimientoMapper.Map(c));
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