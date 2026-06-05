using Mozo.BlEmpresa.Model;
using System.Collections.Generic;

namespace Mozo.AppEmpresa.Interface.Service
{
    public partial interface IPersonaService
    {

        IEnumerable<PersonaModel> GetAll(PersonaModel c);
        PersonaModel GetById(PersonaModel c);
        ArchivoModel GetByIdArchivo(PersonaModel c);

    }

}
