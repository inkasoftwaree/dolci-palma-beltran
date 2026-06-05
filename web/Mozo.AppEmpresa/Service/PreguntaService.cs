using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.AppEmpresa.Service
{
    public class PreguntaService : IPreguntaService
    {
        private readonly IUnitOfWorkPregunta _unitOfWork;

        public PreguntaService(IUnitOfWorkPregunta unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<PreguntaModel> GetAll(PreguntaModel c)
        {
            var result = _unitOfWork.GetAll(PreguntaMapper.Map(c));
            result = result.OrderBy(x => x.NuOrden);
            return result.Select(PreguntaMapper.Map);
        }

        public PreguntaModel GetById(PreguntaModel c)
        {
            var result = _unitOfWork.GetById(PreguntaMapper.Map(c));
            return PreguntaMapper.Map(result);
        }


    }
}