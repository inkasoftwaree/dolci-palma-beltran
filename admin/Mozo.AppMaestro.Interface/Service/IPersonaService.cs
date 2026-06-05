using Mozo.Model;
using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public partial interface IPersonaService
    {
        int Insert(PersonaModel c);
        int Update(PersonaModel c);
        int UpdateState(PersonaModel c);
        int Delete(PersonaModel c);
        IEnumerable<PersonaModel> GetAll(PersonaModel c);
        IEnumerable<PersonaModel> GetAllModal(PersonaModel c);
        IEnumerable<PersonaModel> GetAllActivo(PersonaModel c);
        PersonaModel GetById(PersonaModel c);
        PersonaModel GetRepeat(PersonaModel c);
        int UpdateArchivo(PersonaModel c);

        ArchivoModel GetByIdArchivo(PersonaModel c);

    }

}
