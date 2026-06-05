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
/// t[Jonatan Abregu]	04-05-2020	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkBlogMensaje
    {
        public int Insert(BlogMensajeEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBlog", c.CoBlog ),
                new Parameter("@CoBlogMensaje", c.CoBlogMensaje ),
                new Parameter("@NoPersona", c.NoPersona ),
                new Parameter("@NoMensaje", c.NoMensaje ),
                new Parameter("@NoEmail", c.NoEmail ),
                new Parameter("@CoUsuCre", -100 )
                };
            try
            {
                var result = this.ExecuteScalar<int>(
                "USP_BLOGMENSAJE_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Update(BlogMensajeEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBlog", c.CoBlog ),
            new Parameter("@CoBlogMensaje", c.CoBlogMensaje ),
            new Parameter("@NoPersona", c.NoPersona ),
            new Parameter("@NoMensaje", c.NoMensaje ),
            new Parameter("@NoEmail", c.NoEmail ),
            new Parameter("@CoUsuMod", -100 )
            };
            try
            {
                var result = this.ExecuteScalar<int>(
                "USP_BLOGMENSAJE_UPDATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Delete(BlogMensajeEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBlogMensaje", c.CoBlogMensaje ),
            new Parameter("@CoUsuEli", -100)
            };
            try
            {
                var result = this.ExecuteScalar<int>(
                "USP_BLOGMENSAJE_DELETEBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<BlogMensajeEntity> GetAll(BlogMensajeEntity c)
        {
            var parm = new Parameter[] {
                  new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoBlog", c.CoBlog )
            };
            try
            {
                var result = this.ExecuteReader<BlogMensajeEntity>(
                "USP_BLOGMENSAJE_SELALL"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BlogMensajeEntity GetById(BlogMensajeEntity c)
        {
            var parm = new Parameter[] {
                  new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoBlogMensaje", c.CoBlogMensaje),
            };
            try
            {
                var result = this.ExecuteReaderOne<BlogMensajeEntity>(
                "USP_BLOGMENSAJE_SELBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}