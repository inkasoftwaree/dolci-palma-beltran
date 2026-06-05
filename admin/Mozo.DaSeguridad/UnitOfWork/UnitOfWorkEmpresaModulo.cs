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
    public partial class UnitOfWork : IUnitOfWorkEmpresaModulo
    {



        public int Update(EmpresaModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            
              int result = this.ExecuteScalar<int>(
                "USP_EMPRESAMODULO_UPDATE"
                , ref parm
                );
                return result;
            
        }



        public IEnumerable<EmpresaModuloEntity> GetAll(EmpresaModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa)
                };
            
            
                IEnumerable<EmpresaModuloEntity> r = this.ExecuteReader<EmpresaModuloEntity>(
                "USP_EMPRESAMODULO_SELALL"
                , ref parm
                );
                return r;
           

        }
        public IEnumerable<EmpresaModuloEntity> GetAllActivo(EmpresaModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa)
                };
            
            
                IEnumerable<EmpresaModuloEntity> r = this.ExecuteReader<EmpresaModuloEntity>(
                "USP_EMPRESAMODULO_SELALLACTIVO"
                , ref parm
                );
                return r;
            

        }


    }
}
