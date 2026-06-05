using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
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
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkLocal
    {
        public int Insert(LocalEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@NoLocal", c.NoLocal ),
                new Parameter("@NoDireccion", c.NoDireccion ),
                new Parameter("@CoUbigeo", c.CoUbigeo ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
          
                int result = this.ExecuteScalar<int>(
                "LocalAdd"
                , ref parm
                );
                return result;
          
        }

        public int Update(LocalEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@NoLocal", c.NoLocal ),
                new Parameter("@NoDireccion", c.NoDireccion ),
                new Parameter("@CoUbigeo", c.CoUbigeo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            
                int result = this.ExecuteScalar<int>(
                "LocalEdit"
                , ref parm
                );
                return result;
           
        }

        public int UpdateState(LocalEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

           
                int result = this.ExecuteScalar<int>(
                "LocalEditEst"
                , ref parm
                );
                return result;
           
        }

        public int Delete(LocalEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLocal", c.CoLocal),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin )
            };

          
                int result = this.ExecuteScalar<int>(
                "LocalDel"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<LocalEntity> GetAll(LocalEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };
         
                IEnumerable<LocalEntity> r = this.ExecuteReader<LocalEntity>(
                "LocalGets"
                , ref parm
                );
                return r;
          
        }

        public IEnumerable<LocalEntity> GetAllActivo(LocalEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };
            
                IEnumerable<LocalEntity> r = this.ExecuteReader<LocalEntity>(
                "LocalGetsActivo"
                , ref parm
                );
                return r;
            
        }


        public LocalEntity GetById(LocalEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                  new Parameter("@CoLocal", c.CoLocal)
                };
            
                LocalEntity i = this.ExecuteReaderOne<LocalEntity>(
                "LocalGet"
                , ref parm
                );
                return i;
          

        }


    }

}