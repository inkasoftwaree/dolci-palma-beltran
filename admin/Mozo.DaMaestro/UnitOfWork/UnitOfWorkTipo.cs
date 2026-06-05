using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkTipo
    {
        public int Insert(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoModulo", c.CoModulo),
                new Parameter("@CoTipo", c.CoTipo),
                new Parameter("@CoGrupo", c.CoGrupo ),
                new Parameter("@NoTipo", c.NoTipo ),
                new Parameter("@NoSigla", c.NoSigla ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoTipoPadre", c.CoTipoPadre ),
                new Parameter("@CoGrupoPadre", c.CoGrupoPadre ),
                  new Parameter("@NoIcono", c.NoIcono ),
                new Parameter("@NuOrden", c.NuOrden )
            };

           
                int result = this.ExecuteScalar<int>(
                "USP_TIPO_INSERT"
                , ref parm
                );
                return result;
           
        }


        public int Update(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTipo", c.CoTipo),
                new Parameter("@CoGrupo", c.CoGrupo ),
                new Parameter("@NoTipo", c.NoTipo ),
                new Parameter("@NoSigla", c.NoSigla ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                 new Parameter("@NoIcono", c.NoIcono ),
                new Parameter("@NuOrden", c.NuOrden )
            };

          
                int result = this.ExecuteScalar<int>(
                "USP_TIPO_UPDATE"
                , ref parm
                );
                return result;
           
        }

        public int UpdateState(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTipo", c.CoTipo),
                new Parameter("@CoGrupo", c.CoGrupo ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

           
                int result = this.ExecuteScalar<int>(
                "TIPO_EDIT_EST"
                , CommandType.StoredProcedure
                , ref parm
                );
                return result;
           
        }


        public int Delete(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTipo", c.CoTipo),
                new Parameter("@CoGrupo", c.CoGrupo ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin )
            };

          
                int result = this.ExecuteScalar<int>(
                "TIPO_DEL"
                , ref parm
                );
                return result;
           
        }


        public IEnumerable<TipoEntity> GetAll(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                   new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@NoTipo", c.NoTipo),
                 new Parameter("@CoEstReg", c.CoEstReg)
                };
            
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALL"
                , ref parm
                );
                return r;
         
        }


        public IEnumerable<TipoEntity> GetAllHijo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex),
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupoPadre", c.CoGrupoPadre),
                 new Parameter("@CoTipoPadre", c.CoTipoPadre)
                };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALLHIJO"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public TipoEntity GetById(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoTipo", c.CoTipo)
                };
            try
            {
                TipoEntity i = this.ExecuteReaderOne<TipoEntity>(
                "USP_TIPO_SELBYID"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public TipoEntity GetByIdGrupo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoGrupo", c.CoGrupo),
                 new Parameter("@CoTipo", c.CoTipo)
                };
            try
            {
                TipoEntity i = this.ExecuteReaderOne<TipoEntity>(
                "USP_TIPO_SELBYIDGRUPO"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public IEnumerable<TipoEntity> GetAllActivo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALLACTIVO"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //@CoEmpresa INT,
        //@CoGrupoPadre INT, 
        //@CoTipoPadre INT
        public IEnumerable<TipoEntity> GetAllHijoActivo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupoPadre", c.CoGrupoPadre),
                 new Parameter("@CoTipoPadre", c.CoTipoPadre)
                };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALLHIJOACTIVO"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public IEnumerable<TipoEntity> GetAllHijoActivoXGrupo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALLHIJOACTIVOXGRUPO"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<TipoEntity> GetAllGrupo(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
              new Parameter("@CoEmpresa", c.CoEmpresa),
            new Parameter("@CoModulo", c.CoModulo)
        };
            try
            {
                IEnumerable<TipoEntity> r = this.ExecuteReader<TipoEntity>(
                "USP_TIPO_SELALLGRUPO"
                , ref parm
                );
                return r;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateDefault(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoTipo", c.CoTipo),
                new Parameter("@CoGrupo", c.CoGrupo ),
                new Parameter("@FlDefault", c.FlDefault ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };

            try
            {
                int result = this.ExecuteScalar<int>(
                "TIPO_SET_DEFAULT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public TipoEntity GetPorDefecto(TipoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo)
                };
            try
            {
                TipoEntity i = this.ExecuteReaderOne<TipoEntity>(
                "TIPO_GET_DEFAULT"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<TipoEntity> LoginGet(TipoEntity c)
        {

            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa),
                 new Parameter("@CoGrupo", c.CoGrupo),
                   new Parameter("@CoTipo", c.CoGrupo)
                };
            try
            {
                IEnumerable<TipoEntity> i = this.ExecuteReader<TipoEntity>(
                "LoginTipoGet"
                , ref parm
                );
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


    }


}