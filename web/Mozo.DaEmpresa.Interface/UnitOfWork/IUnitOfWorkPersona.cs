using Mozo.DaEmpresa.Interface.Entity;
using System.Collections.Generic;
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPersona : IUnitOfWork
    {
        IEnumerable<PersonaEntity> GetAll(PersonaEntity c);
        PersonaEntity GetById(PersonaEntity c);
        ArchivoEntity GetByIdArchivo(PersonaEntity c);

    }

}
