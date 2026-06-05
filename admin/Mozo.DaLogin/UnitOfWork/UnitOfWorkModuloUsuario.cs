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
    public partial class UnitOfWork : IUnitOfWorkModuloUsuario
    {
        public ModuloUsuarioEntity GetById(ModuloUsuarioEntity c)
        {
            Parameter[] parm = new Parameter[] {
                   new Parameter("@CoModuloUsuario", c.CoModuloUsuario),
                };
            
                ModuloUsuarioEntity i = this.ExecuteReaderOne<ModuloUsuarioEntity>(
                "USP_MODULOUSUARIO_SELBYID"
                , ref parm
                );
                return i;
            

        }


        //public IEnumerable<ModuloUsuarioEntity> _GetAllPersona(ModuloUsuarioEntity c)
        //{
        //    Parameter[] parm = new Parameter[] {
        //         new Parameter("@CoEmpresa", c.CoEmpresa),
        //           new Parameter("@CoPersona", c.CoPersona),
        //        };
        //    try
        //    {
        //        IEnumerable<ModuloUsuarioEntity> r = this.ExecuteReader<ModuloUsuarioEntity>(
        //        "USP_MODULOUSUARIO_GETALLPERSONA"
        //        , ref parm
        //        );
        //        return r;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}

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




    }
}