using Mozo.Comun.Data;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkBandejaEntrada
    {
        public int Insert(BandejaEntradaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada ),
                new Parameter("@NoPersona", c.NoPersona ),
                new Parameter("@NoEmail", c.NoEmail ),
                new Parameter("@NoTelefono", c.NoTelefono ),
                new Parameter("@NoAsunto", c.NoAsunto ),
                new Parameter("@CoServicio", c.CoServicio ),
                new Parameter("@NoMensaje", c.NoMensaje ),              
                new Parameter("@CoUsuCre", -100 )
                };
            try
            {
                var result = this.ExecuteScalar<int>(
                "USP_BANDEJAENTRADA_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



    }
}