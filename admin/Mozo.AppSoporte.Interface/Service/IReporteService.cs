using Mozo.Model.Soporte;
using System.Collections.Generic;
namespace Mozo.AppSoporte.Interface.Service
{
    public interface IReporteService
    {
        IEnumerable<SoporteModel> GetAllXls(SoporteModel c);
    }
}