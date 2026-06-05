using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.Model.Empresa;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	04-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Service
{
    public class BlogMensajeService : IBlogMensajeService
    {
        private readonly IUnitOfWorkBlogMensaje _unitOfWork;

        public BlogMensajeService(IUnitOfWorkBlogMensaje unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<BlogMensajeModel> GetAll(BlogMensajeModel c)
        {
            var result = _unitOfWork.GetAll(BlogMensajeMapper.Map(c));
            return result.Select(BlogMensajeMapper.Map);
        }

        public BlogMensajeModel GetById(BlogMensajeModel c)
        {
            var result = _unitOfWork.GetById(BlogMensajeMapper.Map(c));
            return BlogMensajeMapper.Map(result);
        }

        public int Insert(BlogMensajeModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(BlogMensajeMapper.Map(c));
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

        public int Delete(BlogMensajeModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(BlogMensajeMapper.Map(c));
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

        public int Update(BlogMensajeModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(BlogMensajeMapper.Map(c));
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

    }
}