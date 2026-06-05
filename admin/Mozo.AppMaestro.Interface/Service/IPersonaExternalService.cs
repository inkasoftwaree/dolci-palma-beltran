using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public partial interface IPersonaExternalService
    {
        int Insert(PersonaModel Persona, List<TelCorModel> TelCorCol, List<TipoPersonaModel> TipoPersonaCol);

    }

}
