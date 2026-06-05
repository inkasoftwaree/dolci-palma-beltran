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
    public partial class UnitOfWork : IUnitOfWorkPerfilPrivilegio
    {
        public int Insert(PerfilPrivilegioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoMenu", c.CoMenu),
                new Parameter("@CoPerfil", c.CoPerfil ),
                new Parameter("@CoPagina", c.CoPagina),
                new Parameter("@CoPaginaPadre", c.CoPaginaPadre),
                    new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };
            
            
                int result = this.ExecuteScalar<int>(
                "PERFIL_PRIVILEGIO_ADD"
                , ref parm
                );
                return result;
           
        }

        public int Delete(PerfilPrivilegioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPerfil", c.CoPerfil)
            };
            
           
                int result = this.ExecuteScalar<int>(
                "PERFIL_PRIVILEGIO_DEL"
                , ref parm
                );
                return result;
           

        }


        public IEnumerable<PerfilPrivilegioEntity> GetAll(PerfilPrivilegioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPerfil", c.CoPerfil)
                };
            
            
                IEnumerable<PerfilPrivilegioEntity> r = this.ExecuteReader<PerfilPrivilegioEntity>(
                "PERFIL_PRIVILEGIO_LST"
                , ref parm
                );
                return r;
           

        }


    }
}