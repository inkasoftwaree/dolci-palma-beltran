using Mozo.Comun.Data;
using Mozo.Entity;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkUbigeo
    {
        public UbigeoEntity GetById(UbigeoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoUbigeo", c.CoUbigeo)
                };
           
                UbigeoEntity i = this.ExecuteReaderOne<UbigeoEntity>(
                "UBIGEOGet"
                , ref parm
                );
                return i;
           
        }

        public IEnumerable<UbigeoEntity> GetAllDepartamento(UbigeoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                };
           
                IEnumerable<UbigeoEntity> r = this.ExecuteReader<UbigeoEntity>(
                "UBIGEOGetsDepartamento"
                , ref parm
                );
                return r;
            
        }
        public IEnumerable<UbigeoEntity> GetAllProvincia(UbigeoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoDepartamento", c.CoDepartamento)
                };
           
                IEnumerable<UbigeoEntity> r = this.ExecuteReader<UbigeoEntity>(
                "UBIGEOGetsProvincia"
                , ref parm
                );
                return r;
           

        }
        public IEnumerable<UbigeoEntity> GetAllDistrito(UbigeoEntity c)
        {
            Parameter[] parm = new Parameter[] {
                 new Parameter("@CoDepartamento", c.CoDepartamento),
                 new Parameter("@CoProvincia", c.CoProvincia)
                };
            
                IEnumerable<UbigeoEntity> r = this.ExecuteReader<UbigeoEntity>(
                "UBIGEOGetsDistrito"
                , ref parm
                );
                return r;
           
        }


    }
}