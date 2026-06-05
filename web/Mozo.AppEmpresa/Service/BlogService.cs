using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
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
        public IEnumerable<BlogModel> GetAllLast(BlogModel c)
        {
            var result = _unitOfWork.GetAllLast(BlogMapper.Map(c));
            return result.Select(BlogMapper.Map);
        }
        public BlogModel GetById(BlogModel c)
        {
            var result = _unitOfWork.GetById(BlogMapper.Map(c));
            return BlogMapper.Map(result);
        }


        public ArchivoModel GetByIdArchivo(BlogModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(BlogMapper.Map(c));
            return ArchivoMapper.Map(result);
        }



    }
}