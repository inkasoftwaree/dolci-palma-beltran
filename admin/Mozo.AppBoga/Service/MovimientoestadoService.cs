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
    public class MovimientoEstadoService : IMovimientoEstadoService
    {
        private readonly IUnitOfWorkMovimientoEstado _unitOfWork;

        public MovimientoEstadoService(IUnitOfWorkMovimientoEstado unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<MovimientoEstadoModel> GetAll(MovimientoEstadoModel c)
        {
            var result = _unitOfWork.GetAll(MovimientoEstadoMapper.Map(c));
            return result.Select(MovimientoEstadoMapper.Map);
        }

        public MovimientoEstadoModel GetById(MovimientoEstadoModel c)
        {
            var result = _unitOfWork.GetById(MovimientoEstadoMapper.Map(c));
            return MovimientoEstadoMapper.Map(result);
        }

        public int Insert(MovimientoEstadoModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(MovimientoEstadoMapper.Map(c));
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

        public int Delete(MovimientoEstadoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(MovimientoEstadoMapper.Map(c));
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

        public int Update(MovimientoEstadoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(MovimientoEstadoMapper.Map(c));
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


        public MovimientoEstadoModel GetLast(MovimientoEstadoModel c)
        {
            var result = _unitOfWork.GetLast(MovimientoEstadoMapper.Map(c));
            return MovimientoEstadoMapper.Map(result);
        }



    }
}