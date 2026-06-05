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
    public partial class UnitOfWork : IUnitOfWorkPermisoExternal
    {
        public int Insert(PermisoEntity Permiso, ModuloUsuarioEntity ModuloUsuario)
        {
            
          
                 int CoPermiso = this.Insert(Permiso);
                if (CoPermiso > 0)
                {                  
                    this.Insert(ModuloUsuario);
                    return CoPermiso;
                }
                return CoPermiso;

           
        }
 


    }


}