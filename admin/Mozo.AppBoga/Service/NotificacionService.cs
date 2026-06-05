using Mozo.AppBoga.Interface.Service;
using Mozo.AppBoga.Mappers;
using Mozo.Model.Boga;
using Mozo.DaBoga.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using Mozo.Model;
using Mozo.Entity;
using Mozo.Comun.Helper.Global;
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
    public class NotificacionService : INotificacionService
    {
        private readonly IUnitOfWorkNotificacion _unitOfWork;

        public NotificacionService(IUnitOfWorkNotificacion unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<NotificacionModel> GetAll(NotificacionModel c)
        {
            var result = _unitOfWork.GetAll(NotificacionMapper.Map(c));
            return result.Select(NotificacionMapper.Map);
        }

        public NotificacionModel GetById(NotificacionModel c)
        {
            var result = _unitOfWork.GetById(NotificacionMapper.Map(c));
            return NotificacionMapper.Map(result);
        }

        public int Insert(NotificacionModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(NotificacionMapper.Map(c));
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

        public int Delete(NotificacionModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(NotificacionMapper.Map(c));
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

        public int Update(NotificacionModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(NotificacionMapper.Map(c));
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


        public int UpdateArchivo(NotificacionModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(NotificacionMapper.Map(c));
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

        public ArchivoModel GetByIdArchivo(NotificacionModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(NotificacionMapper.Map(c));
            return result.Mapper<ArchivoModel>();
        }

        public int GetLastNotificacion(NotificacionModel c)
        {
            return _unitOfWork.GetLastNotificacion(NotificacionMapper.Map(c));
        }

    }
}