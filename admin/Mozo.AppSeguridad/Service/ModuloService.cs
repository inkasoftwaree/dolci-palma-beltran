using Mozo.AppSeguridad.Interface.Service;
using Mozo.AppSeguridad.Mappers;
using Mozo.Model.Seguridad;
using Mozo.DaSeguridad.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppSeguridad.Service
{
    public class ModuloService : IModuloService
    {
        private IUnitOfWorkModulo _unitOfWork;

        public ModuloService(IUnitOfWorkModulo unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(ModuloModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(ModuloMapper.Map(c));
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

        public int Update(ModuloModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(ModuloMapper.Map(c));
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
                throw ex;
            }
            return rows;
        }


        public int UpdateState(ModuloModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(ModuloMapper.Map(c));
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
                throw ex;
            }
            return rows;
        }


        public int Delete(ModuloModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(ModuloMapper.Map(c));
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
                throw ex;
            }
            return rows;
        }


        public IEnumerable<ModuloModel> GetAll()
        {
            var result = _unitOfWork.GetAll();
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(ModuloMapper.Map);


        }

        public IEnumerable<ModuloModel> GetAllActivo()
        {
            var result = _unitOfWork.GetAllActivo();
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(ModuloMapper.Map);
        }

        public IEnumerable<ModuloModel> GetAllActivoSinArea()
        {
            var result = _unitOfWork.GetAllActivoSinArea();
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(ModuloMapper.Map);
        }

        public ModuloModel GetById(ModuloModel c)
        {
            var result = _unitOfWork.GetById(ModuloMapper.Map(c));
            return ModuloMapper.Map(result);
        }









    }
}