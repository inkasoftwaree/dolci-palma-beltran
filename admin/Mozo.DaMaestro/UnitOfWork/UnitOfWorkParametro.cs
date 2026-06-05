using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;

namespace Mozo.DaMaestro.UnitOfWork
{

    public partial class UnitOfWork : IUnitOfWorkParametro
    {


        public int Update(ParametroEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoParametro", c.CoParametro),
                new Parameter("@NoCampo", c.NoCampo ),
                new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoValor", c.NoValor ),
                new Parameter("@NoNombre", c.NoNombre ),
                new Parameter("@NoSigla", c.NoSigla ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin),

            };
           
                int result = this.ExecuteScalar<int>(
                "ParametrosEdit"
                , ref parm
                );
                return result;
           
        }



        /// <summary>
        /// Retorna los parametros de la empresa, se le envia elcodigo de la empresa
        /// </summary>
        /// <param name="c"></param>
        /// <returns></returns>
        public IEnumerable<ParametroEntity> GetAll(ParametroEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };
           
                IEnumerable<ParametroEntity> r = this.ExecuteReader<ParametroEntity>(
                "ParametrosGets"
                , ref parm
                );
                return r;
            

        }

        public ParametroEntity GetById(ParametroEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoParametro", c.CoParametro)
                };
           
                ParametroEntity i = this.ExecuteReaderOne<ParametroEntity>(
                "ParametrosGet"
                , ref parm
                );
                return i;
           

        }


    }
}