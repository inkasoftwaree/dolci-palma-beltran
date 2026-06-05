using Mozo.Comun.Data;
using Mozo.Entity.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
//using System.Data;
//using System.Data.SqlClient;
namespace Mozo.DaMaestro.UnitOfWork
{
    public partial class UnitOfWork : IUnitOfWorkPersonaExternal
    {
        public int Insert(PersonaEntity Persona, List<TelCorEntity> TelCorCol, List<TipoPersonaEntity> TipoPersonaCol)
        {


           
                int CoPersona = this.Insert(Persona);
                if (CoPersona > 0)
                {
                    foreach(TelCorEntity TelCor in TelCorCol)
                    {
                        TelCor.CoPersona = CoPersona;
                        this.Insert(TelCor);
                    }

                    foreach (TipoPersonaEntity TipoPersona in TipoPersonaCol)
                    {
                        TipoPersona.CoPersona = CoPersona;
                        this.InsertAndUpdate(TipoPersona);
                    }
                    return CoPersona;
                }
                return CoPersona;

           


        }



    }
}