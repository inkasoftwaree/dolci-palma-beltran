using Mozo.Comun.Data;
using Mozo.Entity.Empresa;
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
        public int UpdateState(BandejaEntradaEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada ),
            new Parameter("@CoEstReg", c.CoEstReg ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_BANDEJAENTRADA_UPDATESTATE"
                , ref parm
                );
                return result;
          
        }


        public int UpdateFavorito(BandejaEntradaEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada ),
            new Parameter("@FlFavorito", c.FlFavorito ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
           
                var result = this.ExecuteScalar<int>(
                "USP_BANDEJAENTRADA_UPDATEFAVORITO"
                , ref parm
                );
                return result;
           
        }

        public int Delete(BandejaEntradaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada ),
                 new Parameter("@FlSitReg", c.FlSitReg ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
           
                var result = this.ExecuteScalar<int>(
                "USP_BANDEJAENTRADA_DELETEBYID"
                , ref parm
                );
                return result;
          
        }

        public IEnumerable<BandejaEntradaEntity> GetAll(BandejaEntradaEntity c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@NoPersona", c.NoPersona ),
            new Parameter("@CoEtiqueta", c.CoEtiqueta ),
            new Parameter("@FlFavorito", c.FlFavorito ),
            new Parameter("@FlSitReg", c.FlSitReg ),
                };
           
                var result = this.ExecuteReader<BandejaEntradaEntity>(
                "USP_BANDEJAENTRADA_SELALL"
                , ref parm
                );
                return result;
           
        }

        public BandejaEntradaEntity GetById(BandejaEntradaEntity c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBandejaEntrada", c.CoBandejaEntrada )
                };
           
                var result = this.ExecuteReaderOne<BandejaEntradaEntity>(
                "USP_BANDEJAENTRADA_SELBYID"
                , ref parm
                );
                return result;
           
        }



        public int GetQtUnRead(BandejaEntradaEntity c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa )
                };
          
                var result = this.ExecuteScalar<int>(
                "USP_BANDEJAENTRADA_SELQTUNREAD"
                , ref parm
                );
                return result;
           
        }



    }
}