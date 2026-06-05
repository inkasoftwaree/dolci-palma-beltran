using Mozo.Comun.Data;
using Mozo.Entity.Empresa;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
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
        public int Insert(BlogEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@CoSubServicio", c.CoSubServicio),
                new Parameter("@NoTitulo", c.NoTitulo),
                new Parameter("@TxBlog", c.TxBlog),
                 new Parameter("@NoIdeaCentral", c.NoIdeaCentral),
                new Parameter("@FeBlog", c.FeBlog),
                 new Parameter("@CoAutor", c.CoAutor),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_BLOG_INSERT"
                , ref parm
                );
                return result;
            
        }

        public int Update(BlogEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@CoSubServicio", c.CoSubServicio),
                new Parameter("@NoTitulo", c.NoTitulo),
                new Parameter("@TxBlog", c.TxBlog),
                    new Parameter("@NoIdeaCentral", c.NoIdeaCentral),
                new Parameter("@FeBlog", c.FeBlog),
                new Parameter("@CoAutor", c.CoAutor),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            
                var result = this.ExecuteScalar<int>(
                "USP_BLOG_UPDATE"
                , ref parm
                );
                return result;
           
        }

        public int UpdateState(BlogEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_BLOG_UPDATESTATE"
                , ref parm
                );
                return result;
            
        }

        public int Delete(BlogEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            
                var result = this.ExecuteScalar<int>(
                "USP_BLOG_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<BlogEntity> GetAll(BlogEntity c)
        {
            var parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                new Parameter("@CoEmpresa", c.CoEmpresa)
            };
           
                var result = this.ExecuteReader<BlogEntity>(
                "USP_BLOG_SELALL"
                , ref parm
                );
                return result;
           
        }

        public BlogEntity GetById(BlogEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog )
            };
           
                var result = this.ExecuteReaderOne<BlogEntity>(
                "USP_BLOG_SELBYID"
                , ref parm
                );
                return result;
          
        }



        public int UpdateArchivo(BlogEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoBlog", c.CoBlog),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                 new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_BLOG_UPDATEARCHIVO"
                , ref parm
                );
                return result;
          
        }


        public ArchivoEntity GetByIdArchivo(BlogEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoBlog", c.CoBlog)
            };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_BLOG_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
            
        }





    }
}