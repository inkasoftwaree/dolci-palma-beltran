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
    public class ClienteService : IClienteService
    {
        private readonly IUnitOfWorkCliente _unitOfWork;

        public ClienteService(IUnitOfWorkCliente unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ClienteModel> GetAll(ClienteModel c)
        {
            var result = _unitOfWork.GetAll(ClienteMapper.Map(c));
            return result.Select(ClienteMapper.Map);
        }

        public ClienteModel GetById(ClienteModel c)
        {
            var result = _unitOfWork.GetById(ClienteMapper.Map(c));
            return ClienteMapper.Map(result);
        }

        public int Insert(ClienteModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(ClienteMapper.Map(c));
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

        public int Delete(ClienteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(ClienteMapper.Map(c));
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

        public int Update(ClienteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(ClienteMapper.Map(c));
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

        public int UpdateState(ClienteModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(ClienteMapper.Map(c));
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


        public int UpdateArchivo(ClienteModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(ClienteMapper.Map(c));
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

        public ArchivoModel GetByIdArchivo(ClienteModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(ClienteMapper.Map(c));
            return result.Mapper<ArchivoModel>();
        }


    }
}