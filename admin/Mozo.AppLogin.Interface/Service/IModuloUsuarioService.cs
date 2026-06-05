using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppLogin.Interface.Service
{
    public interface IModuloUsuarioService
    {
        ModuloUsuarioModel GetById(ModuloUsuarioModel c);

        IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c);



    }
}
