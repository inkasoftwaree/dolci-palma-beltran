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
    public partial class UnitOfWork : IUnitOfWorkIngreso
    {
       
        public int Update(IngresoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoIngreso", c.CoIngreso),
                new Parameter("@FeUtcIngreso", c.FeUtcIngreso),
                new Parameter("@NoIp", c.NoIp),
                new Parameter("@NoRefreshToken", c.NoRefreshToken)
            };

           
                int result = this.ExecuteScalar<int>(
                "USP_INGRESO_UPDATE"
                , ref parm
                );
                return result;
          
        }


        public IngresoEntity GetByIdActive(IngresoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoIngreso", c.CoIngreso)
            };
           
                IngresoEntity i = this.ExecuteReaderOne<IngresoEntity>(
                "USP_INGRESO_SELBYIDACTIVE"
                , ref parm
                );
                return i;
           

        }
        public int UpdateReNewToken(IngresoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoIngreso", c.CoIngreso),
                new Parameter("@NoRefreshToken", c.NoRefreshToken )
            };

          
                int result = this.ExecuteScalar<int>(
                "USP_INGRESO_UPDATERENEWTOKEN"
                , ref parm
                );
                return result;
           
        }

        public int UpdateCloseToken(IngresoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoIngreso", c.CoIngreso),
                new Parameter("@FeUtcSalida", c.FeUtcSalida )
            };

            int result = this.ExecuteScalar<int>(
                "USP_INGRESO_UPDATECLOSETOKEN"
                , ref parm
                );
                return result;
           
        }
        public int UpdateRevokeToken(IngresoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoIngreso", c.CoIngreso)
               
            };

          
                int result = this.ExecuteScalar<int>(
                "USP_INGRESO_UPDATEREVOKETOKEN"
                , ref parm
                );
                return result;
            
        }



    }
}