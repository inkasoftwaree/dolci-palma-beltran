using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPersonaExternal : IUnitOfWork
    {
        int Insert(PersonaEntity Persona, List<TelCorEntity> TelCorCol, List<TipoPersonaEntity> TipoPersonaCol);

    }

}
