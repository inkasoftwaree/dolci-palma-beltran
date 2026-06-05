using Mozo.Entity.Soporte;
using System.Collections.Generic;
namespace Mozo.DaSoporte.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkEstadistica : IUnitOfWork
    {
        IEnumerable<SoporteEntity> GetAllQtDuracion(SoporteEntity c);      
        IEnumerable<SoporteEntity> GetAllQtClasificacion(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAllQtArea(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAllQtEstado(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAllQtTipoSoporte(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAllQtDia(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAllQtProblema(SoporteEntity c);
        IEnumerable<SoporteEntity> GetAllQtProblemaNulo(SoporteEntity c);

    }
}