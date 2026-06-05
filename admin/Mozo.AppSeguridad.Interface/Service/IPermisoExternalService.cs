using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IPermisoExternalService
    {
        int Insert(PermisoModel Permiso, ModuloUsuarioModel ModuloUsuario);

    }
}
