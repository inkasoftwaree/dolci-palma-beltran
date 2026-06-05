using Mozo.AppBoga.Interface.Service;
using Mozo.AppBoga.Mappers;
using Mozo.Comun.Helper.Global;
using Mozo.DaBoga.Interface.UnitOfWork;
using Mozo.Entity;
using Mozo.Model;
using Mozo.Model.Boga;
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
    public class DocumentoService : IDocumentoService
    {
        private readonly IUnitOfWorkDocumento _unitOfWork;

        public DocumentoService(IUnitOfWorkDocumento unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<DocumentoModel> GetAll(DocumentoModel c)
        {
            var result = _unitOfWork.GetAll(DocumentoMapper.Map(c));
            return result.Select(DocumentoMapper.Map);
        }

        public DocumentoModel GetById(DocumentoModel c)
        {
            var result = _unitOfWork.GetById(DocumentoMapper.Map(c));
            return DocumentoMapper.Map(result);
        }

        public int Insert(DocumentoModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(DocumentoMapper.Map(c));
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
                _unitOfWork.Rollback();throw ex;
            }
            return result;
        }

        public int Delete(DocumentoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(DocumentoMapper.Map(c));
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

        public int Update(DocumentoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(DocumentoMapper.Map(c));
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

        public int UpdateState(DocumentoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(DocumentoMapper.Map(c));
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
        public int UpdateArchivo(DocumentoModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(DocumentoMapper.Map(c));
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

        public ArchivoModel GetByIdArchivo(DocumentoModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(DocumentoMapper.Map(c));
            return result.Mapper<ArchivoModel>();
        }


        public int GetLastDocumento(DocumentoModel c)
        {
            return _unitOfWork.GetLastDocumento(DocumentoMapper.Map(c));
        }


    }
}