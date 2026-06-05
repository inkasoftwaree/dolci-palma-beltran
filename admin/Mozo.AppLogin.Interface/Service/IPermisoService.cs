using Mozo.Model.Seguridad;
namespace Mozo.AppLogin.Interface.Service
{
    public interface IPermisoService
    {
        PermisoModel GetByUser(PermisoModel c);
        PermisoModel GetById(PermisoModel c);

    }
}
