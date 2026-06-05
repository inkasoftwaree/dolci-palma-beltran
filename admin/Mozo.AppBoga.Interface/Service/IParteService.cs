using Mozo.Model.Boga;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.AppBoga.Interface.Service
{
    public interface IParteService
    {
        int Insert(ParteModel c);
        int Update(ParteModel c);
        int Delete(ParteModel c);
        ParteModel GetById(ParteModel c);
        IEnumerable<ParteModel> GetAll(ParteModel c);
    }
}