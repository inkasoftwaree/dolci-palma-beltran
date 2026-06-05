using Mozo.Comun.Data;
using Mozo.Entity.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
using System;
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
    public partial class UnitOfWork : IUnitOfWorkPermiso
    {
        public PermisoEntity GetById(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoPermiso", c.CoPermiso)
                };
                       
                PermisoEntity i = this.ExecuteReaderOne<PermisoEntity>(
                "USP_PERMISO_SELBYID"
                , ref parm
                );
                return i;
           

        }
        public PermisoEntity GetByUser(PermisoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@NoUsuario", c.NoUsuario),
                new Parameter("@NoClave", c.NoClave),
                new Parameter("@FlRegistraIngreso", c.FlRegistraIngreso)
                };
              PermisoEntity i = this.ExecuteReaderOne<PermisoEntity>(
                "USP_PERMISO_SELBYUSER"
                , ref parm
                );
                return i;
           

        }


    }


}