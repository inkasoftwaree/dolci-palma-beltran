using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.Model.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppMaestro.Service
{
    public class TelCorService : ITelCorService
    {
        private IUnitOfWorkTelCor _unitOfWork;

        public TelCorService(IUnitOfWorkTelCor unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(TelCorModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(TelCorMapper.Map(c));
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

        public int Update(TelCorModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(TelCorMapper.Map(c));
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

        public int Delete(TelCorModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(TelCorMapper.Map(c));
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


        public IEnumerable<TelCorModel> GetAll(TelCorModel c)
        {
            var result = _unitOfWork.GetAll(TelCorMapper.Map(c));
            //result.OrderByDescending(s => s.NuOrden);
            return result.Select(TelCorMapper.Map);
        }

        public TelCorModel GetById(TelCorModel c)
        {
            var result = _unitOfWork.GetById(TelCorMapper.Map(c));
            return TelCorMapper.Map(result);
        }



        //Fin Destruir Objetos
    }
}