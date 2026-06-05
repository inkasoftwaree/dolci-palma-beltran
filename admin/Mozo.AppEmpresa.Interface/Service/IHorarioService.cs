using Mozo.Model.Empresa;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.AppEmpresa.Interface.Service
{
    public interface IHorarioService
    {
        int Insert(HorarioModel c);
        int Update(HorarioModel c);
        int Delete(HorarioModel c);
        HorarioModel GetById(HorarioModel c);
        IEnumerable<HorarioModel> GetAll(HorarioModel c);
    }
}