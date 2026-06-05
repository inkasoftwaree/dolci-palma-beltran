using Mozo.Entity;
using Mozo.Entity.Maestro;
using System.Collections.Generic;
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkPersona : IUnitOfWork
    {
        int Insert(PersonaEntity c);
        int Update(PersonaEntity c);
        int UpdateState(PersonaEntity c);
        int Delete(PersonaEntity c);
        IEnumerable<PersonaEntity> GetAll(PersonaEntity c);

        IEnumerable<PersonaEntity> GetAllModal(PersonaEntity c);
        IEnumerable<PersonaEntity> GetAllActivo(PersonaEntity c);
        PersonaEntity GetById(PersonaEntity c);


        int UpdateArchivo(PersonaEntity c);

        ArchivoEntity GetByIdArchivo(PersonaEntity c);


        PersonaEntity GetRepeat(PersonaEntity c);


    }

}
