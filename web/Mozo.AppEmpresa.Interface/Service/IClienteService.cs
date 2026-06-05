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
    public interface IClienteService
    {

        ClienteModel GetById(ClienteModel c);
        IEnumerable<ClienteModel> GetAll(ClienteModel c);
        ArchivoModel GetByIdArchivo(ClienteModel c);
    }
}