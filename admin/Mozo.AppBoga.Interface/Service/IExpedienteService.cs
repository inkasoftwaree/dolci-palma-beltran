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
    public interface IExpedienteService
    {
        int Insert(ExpedienteModel c);
        int Update(ExpedienteModel c);

        int UpdateState(ExpedienteModel c);
        int UpdateResponsable(ExpedienteModel c);
        int Delete(ExpedienteModel c);
        ExpedienteModel GetById(ExpedienteModel c);

        ExpedienteModel GetByIdHead(ExpedienteModel c);
        IEnumerable<ExpedienteModel> GetAll(ExpedienteModel c);

        int GetLastExpediente(ExpedienteModel c);
    }
}