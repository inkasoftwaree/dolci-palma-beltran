using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.Model.Empresa;
using Mozo.DaEmpresa.Interface.UnitOfWork;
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
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Service
{
    public class ServicioEmpresaService : IServicioEmpresaService
    {
        private readonly IUnitOfWorkServicioEmpresa _unitOfWork;

        public ServicioEmpresaService(IUnitOfWorkServicioEmpresa unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ServicioEmpresaModel> GetAll(ServicioEmpresaModel c)
        {
            var result = _unitOfWork.GetAll(ServicioEmpresaMapper.Map(c));
            return result.Select(ServicioEmpresaMapper.Map);
        }

        public ServicioEmpresaModel GetById(ServicioEmpresaModel c)
        {
            var result = _unitOfWork.GetById(ServicioEmpresaMapper.Map(c));
            return ServicioEmpresaMapper.Map(result);
        }

        public int Insert(ServicioEmpresaModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(ServicioEmpresaMapper.Map(c));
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

        public int Delete(ServicioEmpresaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(ServicioEmpresaMapper.Map(c));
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

        public int Update(ServicioEmpresaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(ServicioEmpresaMapper.Map(c));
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


        public int UpdateState(ServicioEmpresaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(ServicioEmpresaMapper.Map(c));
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

        public int UpdateArchivo(ServicioEmpresaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(ServicioEmpresaMapper.Map(c));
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

        public ArchivoModel GetByIdArchivo(ServicioEmpresaModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(ServicioEmpresaMapper.Map(c));
            return result.Mapper<ArchivoModel>();
        }


    }
}