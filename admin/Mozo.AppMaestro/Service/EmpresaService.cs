using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.Comun.Helper.Global;
using Mozo.DaMaestro.Interface.UnitOfWork;
using Mozo.Entity;
using Mozo.Model;
using Mozo.Model.Maestro;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppMaestro.Service
{
    public class EmpresaService : IEmpresaService
    {
        private IUnitOfWorkEmpresa _unitOfWork;

        public EmpresaService(IUnitOfWorkEmpresa unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public int Insert(EmpresaModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(EmpresaMapper.Map(c));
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

        public int Update(EmpresaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(EmpresaMapper.Map(c));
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



        public int UpdateState(EmpresaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(EmpresaMapper.Map(c));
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

        public int Delete(EmpresaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(EmpresaMapper.Map(c));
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

        public IEnumerable<EmpresaModel> GetAll(EmpresaModel c)
        {
            var result = _unitOfWork.GetAll(EmpresaMapper.Map(c));
            result.OrderByDescending(s => s.NoEmpresa);
            return result.Select(EmpresaMapper.Map);
        }

        public IEnumerable<EmpresaModel> GetAllActivo(EmpresaModel c)
        {
            var result = _unitOfWork.GetAllActivo(EmpresaMapper.Map(c));
            result.OrderByDescending(s => s.NoEmpresa);
            return result.Select(EmpresaMapper.Map);
        }

        public EmpresaModel GetById(EmpresaModel c)
        {
            var result = _unitOfWork.GetById(EmpresaMapper.Map(c));
            return EmpresaMapper.Map(result);
        }


        public int UpdateArchivo(EmpresaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(EmpresaMapper.Map(c));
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

        public ArchivoModel GetByIdArchivo(EmpresaModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(EmpresaMapper.Map(c));
            return result.Mapper<ArchivoModel>();
        }

    }
}