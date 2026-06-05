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
    public partial class UnitOfWork : IUnitOfWorkPerfil
    {
        public int Insert(PerfilEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoPerfil", c.CoPerfil),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@NoPerfil", c.NoPerfil ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };

              int result = this.ExecuteScalar<int>(
                "PERFIL_ADD"
                , ref parm
                );
                return result;
           
        }
        public int Update(PerfilEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPerfil", c.CoPerfil),
                new Parameter("@NoPerfil", c.NoPerfil ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

           
                int result = this.ExecuteScalar<int>(
                "PERFIL_EDIT"
                , ref parm
                );
                return result;
           
        }
        public int UpdateState(PerfilEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPerfil", c.CoPerfil),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            
           
                int result = this.ExecuteScalar<int>(
                "PERFIL_EDIT_EST"
                , ref parm
                );
                return result;
          

        }
        public int Delete(PerfilEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPerfil", c.CoPerfil),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };

            
           
                int result = this.ExecuteScalar<int>(
                "PERFIL_DEL"
                , ref parm
                );
                return result;
          
        }
        public IEnumerable<PerfilEntity> GetAll(PerfilEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo)
                };
            
           
                IEnumerable<PerfilEntity> r = this.ExecuteReader<PerfilEntity>(
                "PERFIL_LST"
                , ref parm
                );
                return r;
           
        }
        public IEnumerable<PerfilEntity> GetAllActivo(PerfilEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo)
                };
            
           
                IEnumerable<PerfilEntity> r = this.ExecuteReader<PerfilEntity>(
                "PERFIL_LST_ACTIVOS"
                , ref parm
                );
                return r;
          
        }
        public PerfilEntity GetById(PerfilEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPerfil", c.CoPerfil)
                };
            
          
                PerfilEntity i = this.ExecuteReaderOne<PerfilEntity>(
                "PERFIL_ID"
                , ref parm
                );
                return i;
           

        }


    }
}