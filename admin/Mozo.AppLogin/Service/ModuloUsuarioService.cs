using Mozo.Model.Seguridad;
using Mozo.DaLogin.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Mozo.AppLogin.Interface.Service;
using Mozo.AppLogin.Mappers;

namespace Mozo.AppLogin.Service
{
    public partial class ModuloUsuarioService : IModuloUsuarioService
    {
        private IUnitOfWorkModuloUsuario _unitOfWork;

        public ModuloUsuarioService(IUnitOfWorkModuloUsuario unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c)
        {
            var result = _unitOfWork.GetAllPersona(ModuloUsuarioMapper.Map(c));
            result = result.OrderBy(x=> x.NuOrden);
            return result.Select(ModuloUsuarioMapper.Map);
        }

        //public IEnumerable<ModuloUsuarioModel> _GetAllPersona(ModuloUsuarioModel c)
        //{
        //    var result = _unitOfWork._GetAllPersona(ModuloUsuarioMapper.Map(c));
        //    return result.Select(ModuloUsuarioMapper.Map);
        //}

        public ModuloUsuarioModel GetById(ModuloUsuarioModel c)
        {
            var result = _unitOfWork.GetById(ModuloUsuarioMapper.Map(c));
            return ModuloUsuarioMapper.Map(result);
        }


    }
}