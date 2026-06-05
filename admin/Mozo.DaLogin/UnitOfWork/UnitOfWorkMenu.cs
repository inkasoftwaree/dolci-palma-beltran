using Mozo.Comun.Data;
using Mozo.Entity.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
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
namespace Mozo.DaLogin.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkMenu
    {
        public IEnumerable<MenuEntity> GetAll(MenuEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoPersona", c.CoPersona)
            };
           
               
                IEnumerable<MenuEntity> r = this.ExecuteReader<MenuEntity>(
                "USP_MENU_SELALL"
                , ref parm
                );
                return r;
           

        }

    }
}