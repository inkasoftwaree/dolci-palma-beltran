using Mozo.Model;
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
    public interface INotificacionService
    {
        int Insert(NotificacionModel c);
        int Update(NotificacionModel c);
        int Delete(NotificacionModel c);
        NotificacionModel GetById(NotificacionModel c);
        IEnumerable<NotificacionModel> GetAll(NotificacionModel c);

        int UpdateArchivo(NotificacionModel c);
        ArchivoModel GetByIdArchivo(NotificacionModel c);

        int GetLastNotificacion(NotificacionModel c);
    }
}