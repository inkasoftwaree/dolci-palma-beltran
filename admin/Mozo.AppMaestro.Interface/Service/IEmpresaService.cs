using Mozo.Model;
using Mozo.Model.Maestro;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public interface IEmpresaService
    {
        int Insert(EmpresaModel c);
        int Update(EmpresaModel c);
        int UpdateState(EmpresaModel c);
        int Delete(EmpresaModel c);
        EmpresaModel GetById(EmpresaModel c);
        IEnumerable<EmpresaModel> GetAll(EmpresaModel c);
        IEnumerable<EmpresaModel> GetAllActivo(EmpresaModel c);

        int UpdateArchivo(EmpresaModel c);
        ArchivoModel GetByIdArchivo(EmpresaModel c);
    }
}
