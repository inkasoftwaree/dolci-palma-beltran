using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	07-05-2020	Created
///</history>
namespace Mozo.AppEmpresa.Service
{
    public class ClienteService : IClienteService
    {
        private readonly IUnitOfWorkCliente _unitOfWork;

        public ClienteService(IUnitOfWorkCliente unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<ClienteModel> GetAll(ClienteModel c)
        {
            var result = _unitOfWork.GetAll(ClienteMapper.Map(c));
            return result.Select(ClienteMapper.Map);
        }

        public ClienteModel GetById(ClienteModel c)
        {
            var result = _unitOfWork.GetById(ClienteMapper.Map(c));
            return ClienteMapper.Map(result);
        }

        public ArchivoModel GetByIdArchivo(ClienteModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(ClienteMapper.Map(c));
            return ArchivoMapper.Map(result);
        }


    }
}