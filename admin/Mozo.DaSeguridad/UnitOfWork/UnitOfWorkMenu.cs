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
    public partial class UnitOfWork : IUnitOfWorkMenu
    {

        public int Insert(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoMenu", c.CoMenu),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoMenu", c.NoMenu ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };

            
            
                int result = this.ExecuteScalar<int>(
                "MENU_ADD"
                , ref parm
                );
                return result;
           
        }
        public int Update(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoMenu", c.CoMenu),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoMenu", c.NoMenu ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            
           
                int result = this.ExecuteScalar<int>(
                "MENU_EDIT"
                , ref parm
                );
                return result;
           
        }

        public int UpdateState(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoMenu", c.CoMenu),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            
            
                int result = this.ExecuteScalar<int>(
                "MENU_EDIT_EST"
                , ref parm
                );
                return result;
           
        }
        public int Delete(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoMenu", c.CoMenu),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };

            
           
                int result = this.ExecuteScalar<int>(
                "MENU_DEL"
                , ref parm
                );
                return result;
            

        }

        public IEnumerable<MenuEntity> GetAll(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoModulo", c.CoModulo)
                };
            
           
                IEnumerable<MenuEntity> r = this.ExecuteReader<MenuEntity>(
                "MenuGets"
                , ref parm
                );
                return r;
           

        }

        public IEnumerable<MenuEntity> GetAllActivo(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoModulo", c.CoModulo)
                };
            
           
                IEnumerable<MenuEntity> r = this.ExecuteReader<MenuEntity>(
                "MenuGetsActivo"
                , ref parm
                );
                return r;
            

        }
        public MenuEntity GetById(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoModulo", c.CoModulo),
                  new Parameter("@CoMenu", c.CoMenu)
                };
            
            
                MenuEntity r = this.ExecuteReaderOne<MenuEntity>(
                "MENU_ID"
                , ref parm
                );
                return r;
            

        }


    }
}