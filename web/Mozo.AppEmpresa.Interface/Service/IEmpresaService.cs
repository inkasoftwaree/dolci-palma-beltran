using Mozo.BlEmpresa.Model;
using System.Collections.Generic;

namespace Mozo.AppEmpresa.Interface.Service
{
    public interface IEmpresaService
    {
        EmpresaModel GetById(EmpresaModel c);
        IEnumerable<EmpresaModel> GetAll(EmpresaModel c);
        ArchivoModel GetByIdArchivo(EmpresaModel c);

    }
}
