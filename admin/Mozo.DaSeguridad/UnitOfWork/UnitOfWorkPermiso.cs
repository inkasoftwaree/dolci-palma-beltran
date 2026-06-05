using Mozo.Comun.Data;
using Mozo.Entity.Seguridad;
using Mozo.DaSeguridad.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.DaSeguridad.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPermiso
    {
        public int Insert(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoPermiso", c.CoPermiso),
                new Parameter("@CoPersona", c.CoPersona),
                new Parameter("@NoUsuario", c.NoUsuario ),
                new Parameter("@NoClave", c.NoClave),
                new Parameter("@FeCaduca", c.FeCaduca),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            
                int result = this.ExecuteScalar<int>(
                "USP_PERMISO_INSERT"
                , ref parm
                );
                return result;
           
        }
        public int Update(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoPermiso", c.CoPermiso),
                new Parameter("@CoPersona", c.CoPersona),
                new Parameter("@NoUsuario", c.NoUsuario ),
                new Parameter("@NoClave", c.NoClave),
                new Parameter("@FeCaduca", c.FeCaduca),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            
          
                int result = this.ExecuteScalar<int>(
                "USP_PERMISO_UPDATE"
                , ref parm
                );
                return result;
           
        }
        public int UpdatePassword(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoPermiso", c.CoPermiso),
                new Parameter("@NoClaveNuevo", c.NoClaveNuevo),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            
           
                int result = this.ExecuteScalar<int>(
                "USP_PERMISO_UPDATEPASSWORD"
                , ref parm
                );
                return result;
           

        }
        public int UpdateState(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoPermiso", c.CoPermiso),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            
         
                int result = this.ExecuteScalar<int>(
                "USP_PERMISO_UPDATESTATE"
                , ref parm
                );
                return result;
          

        }


        public IEnumerable<PermisoEntity> GetAllActivo(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa)
                };
            
          
                IEnumerable<PermisoEntity> r = this.ExecuteReader<PermisoEntity>(
                "USP_PERMISO_SELALLACTIVO"
                , ref parm
                );
                return r;
           
        }

        public PermisoEntity GetById(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoPersona", c.CoPersona)
                };
            
           
                PermisoEntity i = this.ExecuteReaderOne<PermisoEntity>(
                "USP_PERMISO_SELBYID"
                , ref parm
                );
                return i;
           
        }

        public IEnumerable<PermisoEntity> GetAll(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@NoPersona", c.NoPersona),
                 new Parameter("@NoUsuario", c.NoPersona)
                };
            
           
                IEnumerable<PermisoEntity> r = this.ExecuteReader<PermisoEntity>(
                "USP_PERMISO_SELALL"
                , ref parm
                );
                return r;
           

        }


    }


}