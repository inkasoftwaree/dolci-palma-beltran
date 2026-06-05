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
    public partial class UnitOfWork : IUnitOfWorkModulo
    {

        public int Insert(ModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@NoModulo", c.NoModulo),
                new Parameter("@NoArea", c.NoArea ),
                new Parameter("@NoModuloDescripcion", c.NoModuloDescripcion ),
                new Parameter("@NoCarpetaVirtual", c.NoCarpetaVirtual ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoIcono", c.NoIcono ),
                new Parameter("@FlArea", c.FlArea ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin)
            };

            
           
                int result = this.ExecuteScalar<int>(
                "MODULO_ADD"
                , ref parm
                );
                return result;
            
        }


        public int Update(ModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@NoModulo", c.NoModulo),
                new Parameter("@NoArea", c.NoArea ),
                new Parameter("@NoModuloDescripcion", c.NoModuloDescripcion ),
                new Parameter("@NoCarpetaVirtual", c.NoCarpetaVirtual ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoIcono", c.NoIcono ),
                new Parameter("@FlArea", c.FlArea ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            
          
                int result = this.ExecuteScalar<int>(
                "MODULO_EDIT"
                , ref parm
                );
                return result;
           
        }


        public int UpdateState(ModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            
           
                int result = this.ExecuteScalar<int>(
                "ModuloEditEst"
                , ref parm
                );
                return result;
           
        }


        public int Delete(ModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoModulo", c.CoModulo),
            };

            
           
                int result = this.ExecuteScalar<int>(
                "MODULO_DEL"
                , ref parm
                );
                return result;
           

        }


        public IEnumerable<ModuloEntity> GetAll()
        {
            Parameter[] parm = new Parameter[] {
                };
            
            
                IEnumerable<ModuloEntity> r = this.ExecuteReader<ModuloEntity>(
                "MODULO_LST"
                , ref parm
                );
                return r;
          

        }

        public IEnumerable<ModuloEntity> GetAllActivo()
        {
            Parameter[] parm = new Parameter[] {
                };
            
           
                IEnumerable<ModuloEntity> r = this.ExecuteReader<ModuloEntity>(
                "ModuloGetsActivo"
                , ref parm
                );
                return r;
            

        }

        public IEnumerable<ModuloEntity> GetAllActivoSinArea()
        {
            Parameter[] parm = new Parameter[] {
                };
            
           
                IEnumerable<ModuloEntity> r = this.ExecuteReader<ModuloEntity>(
                "ModuloGetsActivoSinArea"
                , ref parm
                );
                return r;
           
        }

        public ModuloEntity GetById(ModuloEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoModulo", c.CoModulo)
                };
            
            
                ModuloEntity r = this.ExecuteReaderOne<ModuloEntity>(
                "MODULO_ID"
                , ref parm
                );
                return r;
           

        }

    }
}
