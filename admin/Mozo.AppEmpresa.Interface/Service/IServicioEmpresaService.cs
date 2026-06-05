using Mozo.Model;
using Mozo.Model.Empresa;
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
        int Insert(ServicioEmpresaModel c);
        int Update(ServicioEmpresaModel c);
        int UpdateState(ServicioEmpresaModel c);
        int Delete(ServicioEmpresaModel c);
        ServicioEmpresaModel GetById(ServicioEmpresaModel c);
        IEnumerable<ServicioEmpresaModel> GetAll(ServicioEmpresaModel c);


        int UpdateArchivo(ServicioEmpresaModel c);
        ArchivoModel GetByIdArchivo(ServicioEmpresaModel c);

    }
}