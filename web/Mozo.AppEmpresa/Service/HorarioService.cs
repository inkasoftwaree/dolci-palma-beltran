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
    public class HorarioService : IHorarioService
    {
        private readonly IUnitOfWorkHorario _unitOfWork;

        public HorarioService(IUnitOfWorkHorario unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<HorarioModel> GetAll(HorarioModel c)
        {
            var result = _unitOfWork.GetAll(HorarioMapper.Map(c));
            result = result.OrderBy(x => x.CoDia);
            return result.Select(HorarioMapper.Map);
        }

        public HorarioModel GetById(HorarioModel c)
        {
            var result = _unitOfWork.GetById(HorarioMapper.Map(c));
            return HorarioMapper.Map(result);
        }



    }
}