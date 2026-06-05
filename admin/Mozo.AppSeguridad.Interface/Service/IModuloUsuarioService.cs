using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IModuloUsuarioService
    {
        int Insert(ModuloUsuarioModel c);
        int Update(ModuloUsuarioModel c);
        int UpdateConfiguracion(ModuloUsuarioModel c);
        int Delete(ModuloUsuarioModel c);
        IEnumerable<ModuloUsuarioModel> GetAllModulo(ModuloUsuarioModel c);
        IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c);

        ModuloUsuarioModel GetById(ModuloUsuarioModel c);

    }
}
