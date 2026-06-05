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
    public partial class UnitOfWork : IUnitOfWorkModuloUsuario
    {
        public int Insert(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModuloUsuario", c.CoModuloUsuario),
                new Parameter("@CoModulo", c.CoModulo ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@CoPerfil", c.CoPerfil ),
                new Parameter("@FeExpiracion", c.FeExpiracion)
            };
                int result = this.ExecuteScalar<int>(
                "USP_MODULOUSUARIO_INSERT"
                , ref parm
                );
                return result;            
        }

        public int Update(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModuloUsuario", c.CoModuloUsuario),
                new Parameter("@CoModulo", c.CoModulo ),
                new Parameter("@CoPersona", c.CoPersona ),
                new Parameter("@CoPerfil", c.CoPerfil ),
                new Parameter("@FeExpiracion", c.FeExpiracion)
            };

                int result = this.ExecuteScalar<int>(
                "USP_MODULOUSUARIO_UPDATE"
                , ref parm
                );
                return result;
           

        }
        public int UpdateConfiguracion(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModuloUsuario", c.CoModuloUsuario),
                new Parameter("@TxConfiguracion", c.TxConfiguracion )
            };

            
                int result = this.ExecuteScalar<int>(
                "USP_MODULOUSUARIO_UPDATECONFIGURACION"
                , ref parm
                );
                return result;
           
        }
        public int Delete(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModuloUsuario", c.CoModuloUsuario)
            };

                int result = this.ExecuteScalar<int>(
                "USP_MODULOUSUARIO_DELETE"
                , ref parm
                );
                return result;
           
        }
        public IEnumerable<ModuloUsuarioEntity> GetAllModulo(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoModulo", c.CoModulo),
                };
                IEnumerable<ModuloUsuarioEntity> r = this.ExecuteReader<ModuloUsuarioEntity>(
                "USP_MODULOUSUARIO_SELALLMODULO"
                , ref parm
                );
                return r;
           
        }
        public IEnumerable<ModuloUsuarioEntity> GetAllPersona(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                  new Parameter("@CoEmpresa", c.CoEmpresa),
                   new Parameter("@CoPersona", c.CoPersona),
                };
                IEnumerable<ModuloUsuarioEntity> r = this.ExecuteReader<ModuloUsuarioEntity>(
                "USP_MODULOUSUARIO_SELALLPERSONA"
                , ref parm
                );
                return r;
           
        }

        public ModuloUsuarioEntity GetById(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoModuloUsuario", c.CoModuloUsuario)
                };
           
                ModuloUsuarioEntity r = this.ExecuteReaderOne<ModuloUsuarioEntity>(
                "USP_MODULOUSUARIO_SELBYID"
                , ref parm
                );
                return r;
            
        }


    }
}