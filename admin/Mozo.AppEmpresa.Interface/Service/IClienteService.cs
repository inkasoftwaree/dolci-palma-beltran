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
    public interface IClienteService
    {
        int Insert(ClienteModel c);
        int Update(ClienteModel c);
        int UpdateState(ClienteModel c);
        int Delete(ClienteModel c);
        ClienteModel GetById(ClienteModel c);
        IEnumerable<ClienteModel> GetAll(ClienteModel c);
        int UpdateArchivo(ClienteModel c);
        ArchivoModel GetByIdArchivo(ClienteModel c);
    }
}