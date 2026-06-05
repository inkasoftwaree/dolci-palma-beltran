using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IModuloService
    {
        int Insert(ModuloModel c);
        int Update(ModuloModel c);
        int UpdateState(ModuloModel c);
        int Delete(ModuloModel c);
        IEnumerable<ModuloModel> GetAll();
        IEnumerable<ModuloModel> GetAllActivo();
        IEnumerable<ModuloModel> GetAllActivoSinArea();
        ModuloModel GetById(ModuloModel c);

    }
}
