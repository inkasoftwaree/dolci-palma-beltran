using Mozo.BlEmpresa.Model;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Interface.Service
{
    public interface IServicioEmpresaService
    {

        ServicioEmpresaModel GetById(ServicioEmpresaModel c);
        IEnumerable<ServicioEmpresaModel> GetAll(ServicioEmpresaModel c);
        IEnumerable<ServicioEmpresaModel> GetAllList(ServicioEmpresaModel c);
        ArchivoModel GetByIdArchivo(ServicioEmpresaModel c);

    }
}