using Mozo.Model.Seguridad;
using System.Collections.Generic;

namespace Mozo.AppSeguridad.Interface.Service
{
    public interface IEmpresaModuloService
    {
        int Update(EmpresaModuloModel c);
        IEnumerable<EmpresaModuloModel> GetAll(EmpresaModuloModel c);
        IEnumerable<EmpresaModuloModel> GetAllActivo(EmpresaModuloModel c);

    }
}
