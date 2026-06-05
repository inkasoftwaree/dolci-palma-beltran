using Mozo.Entity;
using Mozo.Entity.Boga;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.DaBoga.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkNotificacion : IUnitOfWork
    {
        int Insert(NotificacionEntity c);
        int Update(NotificacionEntity c);
        int Delete(NotificacionEntity c);
        NotificacionEntity GetById(NotificacionEntity c);
        IEnumerable<NotificacionEntity> GetAll(NotificacionEntity c);
        int UpdateArchivo(NotificacionEntity c);
        ArchivoEntity GetByIdArchivo(NotificacionEntity c);

        int GetLastNotificacion(NotificacionEntity c);

    }
}