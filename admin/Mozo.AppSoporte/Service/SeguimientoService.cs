using Mozo.AppSoporte.Interface.Service;
using Mozo.AppSoporte.Mappers;
using Mozo.Model.Soporte;
using Mozo.DaSoporte.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Mozo.Model;
using Mozo.Entity;
using Mozo.Comun.Helper.Global;

namespace Mozo.AppSoporte.Service
{
    public class SeguimientoService : ISeguimientoService
    {
        private IUnitOfWorkSeguimiento _unitOfWork;

        public SeguimientoService(IUnitOfWorkSeguimiento unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
             
        public int Insert(SeguimientoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(SeguimientoMapper.Map(c));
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

        public int Update(SeguimientoModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(SeguimientoMapper.Map(c));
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
                _unitOfWork.Rollback();
            }
            return rows;
        }

        public int Delete(SeguimientoModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(SeguimientoMapper.Map(c));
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
                _unitOfWork.Rollback();
            }
            return rows;
        }

        public IEnumerable<SeguimientoModel> GetAll(SeguimientoModel c)
        {
            var result = _unitOfWork.GetAll(SeguimientoMapper.Map(c));
            return result.Select(SeguimientoMapper.Map);
        }

        public SeguimientoModel GetById(SeguimientoModel c)
        {
            var result = _unitOfWork.GetById(SeguimientoMapper.Map(c));
            return SeguimientoMapper.Map(result);
        }
        public int UpdateArchivo(SeguimientoModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(SeguimientoMapper.Map(c));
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
                _unitOfWork.Rollback();
            }
            return rows;
        }

        //public ArchivoModel GetByIdArchivo(SeguimientoModel c)
        //{
        //    ArchivoEntity result = _unitOfWork.GetByIdArchivo(SeguimientoMapper.Map(c));
        //    return ArchivoMapper.Map(result);
        //}

        public ArchivoModel GetByIdArchivo(SeguimientoModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(SeguimientoMapper.Map(c));
            return result.Mapper<ArchivoModel>();
            //Mapper
        }

    }
}