using Mozo.Model.Soporte;
using System.Collections.Generic;
namespace Mozo.AppSoporte.Interface.Service{  
    public partial interface IEstadisticaService 
    {
        IEnumerable<SoporteModel> GetAllQtDuracion(SoporteModel c);      
        IEnumerable<SoporteModel> GetAllQtClasificacion(SoporteModel c);
        IEnumerable<SoporteModel> GetAllQtArea(SoporteModel c);
        IEnumerable<SoporteModel> GetAllQtEstado(SoporteModel c);
        IEnumerable<SoporteModel> GetAllQtTipoSoporte(SoporteModel c);
        IEnumerable<SoporteModel> GetAllQtDia(SoporteModel c);
        IEnumerable<SoporteModel> GetAllQtProblema(SoporteModel c);
        IEnumerable<SoporteModel> GetAllQtProblemaNulo(SoporteModel c);

    }
}