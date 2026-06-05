using Mozo.Model.Maestro;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18-04-2020	Created
///</history>
namespace Mozo.AppMaestro.Interface.Service
{
    public interface ITipoPersonaService
    {
        int InsertAndUpdate(TipoPersonaModel c);
        //TipoPersonaModel GetById(TipoPersonaModel c);
        //IEnumerable<TipoPersonaModel> GetAll(TipoPersonaModel c);
        IEnumerable<TipoPersonaModel> GetAllByEmpresaActive(TipoPersonaModel c);
        IEnumerable<TipoPersonaModel> GetAllByModuloActive(TipoPersonaModel c);

        IEnumerable<TipoPersonaModel> GetAllByEmpresa(TipoPersonaModel c);
        //IEnumerable<TipoPersonaModel> GetAllEmpresaTipoPersona(TipoPersonaModel c);

    }
}