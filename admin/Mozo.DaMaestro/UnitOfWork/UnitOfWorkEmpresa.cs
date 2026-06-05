using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using Mozo.Entity;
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
    public partial class UnitOfWork : IUnitOfWorkEmpresa
    {
        public int Insert(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@NoEmpresa", c.NoEmpresa),
                new Parameter("@NoCorreo", c.NoCorreo ),
                 new Parameter("@NoVision", c.NoVision),
                new Parameter("@NoMision", c.NoMision),
                new Parameter("@TxQuienSoy", c.TxQuienSoy ),
                 new Parameter("@NoDireccion", c.NoDireccion),
                new Parameter("@CoUbigeo", c.CoUbigeo),
                new Parameter("@NoTelefono", c.NoTelefono ),
                 new Parameter("@NoCelular", c.NoCelular),
                new Parameter("@NoUrl", c.NoUrl),
                new Parameter("@NoUrlFacebook", c.NoUrlFacebook ),
                 new Parameter("@NoUrlTwitter", c.NoUrlTwitter),
                new Parameter("@NoUrlYoutube", c.NoUrlYoutube),
                new Parameter("@NoUrlLinkedLn", c.NoUrlLinkedLn ),
                new Parameter("@NoCorreoClave", c.NoCorreoClave ),
                new Parameter("@CoUsuCre",  c.CoUsuarioLogin) //this.Context.UserId
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_EMPRESA_INSERT"
                , ref parm
                );
                return result;
           
        }
        public int Update(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@NoEmpresa", c.NoEmpresa),
                new Parameter("@NoCorreo", c.NoCorreo ),
                 new Parameter("@NoVision", c.NoVision),
                new Parameter("@NoMision", c.NoMision),
                new Parameter("@TxQuienSoy", c.TxQuienSoy ),
                 new Parameter("@NoDireccion", c.NoDireccion),
                new Parameter("@CoUbigeo", c.CoUbigeo),
                new Parameter("@NoTelefono", c.NoTelefono ),
                 new Parameter("@NoCelular", c.NoCelular),
                new Parameter("@NoUrl", c.NoUrl),
                new Parameter("@NoUrlFacebook", c.NoUrlFacebook ),
                 new Parameter("@NoUrlTwitter", c.NoUrlTwitter),
                new Parameter("@NoUrlYoutube", c.NoUrlYoutube),
                new Parameter("@NoUrlLinkedLn", c.NoUrlLinkedLn ),
                new Parameter("@NoCorreoClave", c.NoCorreoClave ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_EMPRESA_UPDATE"
                , ref parm
                );
                return result;
           
        }



        public int UpdateState(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

           
                int result = this.ExecuteScalar<int>(
                "USP_EMPRESA_UPDATESTATE"
                , ref parm
                );
                return result;
           
        }

        public int Delete(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoUsuEli ", c.CoUsuarioLogin )
            };

          
                int result = this.ExecuteScalar<int>(
                "USP_EMPRESA_DELETEBYID"
                , ref parm
                );
                return result;
           
        }

        public IEnumerable<EmpresaEntity> GetAll(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                };
           
                IEnumerable<EmpresaEntity> r = this.ExecuteReader<EmpresaEntity>(
                "USP_EMPRESA_SELALL"
                , ref parm
                );
                return r;
           
        }

        public IEnumerable<EmpresaEntity> GetAllActivo(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                };
           
                IEnumerable<EmpresaEntity> r = this.ExecuteReader<EmpresaEntity>(
                "USP_EMPRESA_SELALLACTIVO"
                , ref parm
                );
                return r;
           
        }


        public EmpresaEntity GetById(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };
            
                EmpresaEntity i = this.ExecuteReaderOne<EmpresaEntity>(
                "USP_EMPRESA_SELBYID"
                , ref parm
                );
                return i;
            
        }

        public int UpdateArchivo(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@BlArchivo", c.Archivo.BlArchivo),
                new Parameter("@NoArchivo", c.Archivo.NoArchivo ),
                 new Parameter("@NoExtension", c.Archivo.NoExtension),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
           
                int result = this.ExecuteScalar<int>(
                "USP_EMPRESA_UPDATEARCHIVO"
                , ref parm
                );
                return result;
           
        }


        public ArchivoEntity GetByIdArchivo(EmpresaEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa)
                };
           
                ArchivoEntity i = this.ExecuteReaderOne<ArchivoEntity>(
                "USP_EMPRESA_SELBYIDARCHIVO"
                , ref parm
                );
                return i;
           
        }

    }
}