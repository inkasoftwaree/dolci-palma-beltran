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
    public interface IPreguntaService
    {
        int Insert(PreguntaModel c);
        int Update(PreguntaModel c);
        int Delete(PreguntaModel c);
        PreguntaModel GetById(PreguntaModel c);
        IEnumerable<PreguntaModel> GetAll(PreguntaModel c);
    }
}