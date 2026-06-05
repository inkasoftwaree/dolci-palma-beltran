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
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.AppEmpresa.Service
{
    public class BlogService : IBlogService
    {
        private readonly IUnitOfWorkBlog _unitOfWork;

        public BlogService(IUnitOfWorkBlog unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<BlogModel> GetAll(BlogModel c)
        {
            var result = _unitOfWork.GetAll(BlogMapper.Map(c));
            return result.Select(BlogMapper.Map);
        }

        public BlogModel GetById(BlogModel c)
        {
            var result = _unitOfWork.GetById(BlogMapper.Map(c));
            return BlogMapper.Map(result);
        }

        public int Insert(BlogModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(BlogMapper.Map(c));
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

        public int Delete(BlogModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(BlogMapper.Map(c));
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

        public int Update(BlogModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(BlogMapper.Map(c));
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


        public int UpdateState(BlogModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(BlogMapper.Map(c));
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



        public int UpdateArchivo(BlogModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(BlogMapper.Map(c));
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

        public ArchivoModel GetByIdArchivo(BlogModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(BlogMapper.Map(c));
            return result.Mapper<ArchivoModel>();
        }



    }
}