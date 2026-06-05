using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.Entity;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppEmpresa.Service
{
    public class PersonaService : IPersonaService
    {
        private IUnitOfWorkPersona _unitOfWork;

        public PersonaService(IUnitOfWorkPersona unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<PersonaModel> GetAll(PersonaModel c)
        {
            var result = _unitOfWork.GetAll(PersonaMapper.Map(c));
            //result.OrderByDescending(s => s.NuOrden);
            return result.Select(PersonaMapper.Map);
        }

        public PersonaModel GetById(PersonaModel c)
        {
            var result = _unitOfWork.GetById(PersonaMapper.Map(c));
            return PersonaMapper.Map(result);
        }

        public ArchivoModel GetByIdArchivo(PersonaModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(PersonaMapper.Map(c));
            return ArchivoMapper.Map(result);
        }

    }
}