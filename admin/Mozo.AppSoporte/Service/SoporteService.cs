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
using Mozo.Model.Maestro;
using Mozo.AppMaestro.Mappers;
using Mozo.Comun.Helper.Global;

namespace Mozo.AppSoporte.Service
{
    public class SoporteService : ISoporteService
    {
        private IUnitOfWorkSoporte _unitOfWork;

        public SoporteService(IUnitOfWorkSoporte unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
       
        public int Insert(SoporteModel Soporte)
        {
            //Soporte.CoCliente = Persona.CoPersona;
            //Soporte.CoArea = Persona.CoArea;

            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(SoporteMapper.Map(Soporte));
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

        public int Update(SoporteModel Soporte)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(SoporteMapper.Map(Soporte));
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

        public int Delete(SoporteModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(SoporteMapper.Map(c));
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
        public int CloseEmail(SoporteModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.CloseEmail(SoporteMapper.Map(c));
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
              
    


        public IEnumerable<SoporteModel> GetAllOpen(SoporteModel c)
        {
            var result = _unitOfWork.GetAllOpen(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
        public IEnumerable<SoporteModel> GetAll(SoporteModel c)
        {
            var result = _unitOfWork.GetAll(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
        public SoporteModel GetById(SoporteModel c)
        {
            var result = _unitOfWork.GetById(SoporteMapper.Map(c));
            return SoporteMapper.Map(result);
        }
        public SoporteModel GetByIdEmail(SoporteModel c)
        {
            var result = _unitOfWork.GetByIdEmail(SoporteMapper.Map(c));
            return SoporteMapper.Map(result);
        }
        public int UpdateArchivo(SoporteModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(SoporteMapper.Map(c));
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


        public ArchivoModel GetByIdArchivo(SoporteModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(SoporteMapper.Map(c));
            return result.Mapper<ArchivoModel>();
            //Mapper
        }


    }
}