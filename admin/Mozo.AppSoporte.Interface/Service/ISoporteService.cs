using Mozo.Model;
using Mozo.Model.Maestro;
using Mozo.Model.Soporte;
using System.Collections.Generic;
namespace Mozo.AppSoporte.Interface.Service
{
    public interface ISoporteService
    {
        int Insert(SoporteModel Soporte);
        int Update(SoporteModel Soporte);
        int Delete(SoporteModel c);
        int CloseEmail(SoporteModel c);
        IEnumerable<SoporteModel> GetAllOpen(SoporteModel c);
        IEnumerable<SoporteModel> GetAll(SoporteModel c);
        SoporteModel GetByIdEmail(SoporteModel c);
        SoporteModel GetById(SoporteModel c);
        int UpdateArchivo(SoporteModel c);
        ArchivoModel GetByIdArchivo(SoporteModel c);

    }
}