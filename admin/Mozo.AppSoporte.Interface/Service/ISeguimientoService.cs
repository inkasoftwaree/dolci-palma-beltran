using Mozo.Model;
using Mozo.Model.Soporte;
using System.Collections.Generic;
namespace Mozo.AppSoporte.Interface.Service
{
    public interface ISeguimientoService
    {

        int Insert(SeguimientoModel c);
        int Update(SeguimientoModel c);

        int Delete(SeguimientoModel c);
        IEnumerable<SeguimientoModel> GetAll(SeguimientoModel c);
        SeguimientoModel GetById(SeguimientoModel c);
        int UpdateArchivo(SeguimientoModel c);
        ArchivoModel GetByIdArchivo(SeguimientoModel c);
        


    }
}