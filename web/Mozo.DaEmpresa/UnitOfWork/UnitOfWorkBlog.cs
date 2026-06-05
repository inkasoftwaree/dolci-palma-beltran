using Mozo.Comun.Data;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	25-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkBlog
    {

        public IEnumerable<BlogEntity> GetAll(BlogEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@NuPageSize", c.NuPageSize),
                new Parameter("@NuPageIndex", c.NuPageIndex),
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@NoTitulo", c.NoTitulo),
                new Parameter("@CoAreaEstudio", c.@CoAreaEstudio)
            };
            try
            {
                var result = this.ExecuteReader<BlogEntity>(
                "USP_BLOG_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<BlogEntity> GetAllLast(BlogEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa),
            };
            try
            {
                var result = this.ExecuteReader<BlogEntity>(
                "USP_BLOG_SELALLLAST"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public BlogEntity GetById(BlogEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog )
            };
            try
            {
                var result = this.ExecuteReaderOne<BlogEntity>(
                "USP_BLOG_SELBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public ArchivoEntity GetByIdArchivo(BlogEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoBlog", c.CoBlog)
            };
            try
            {
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_BLOG_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }





    }
}