using Mozo.Model;
using System.Collections.Generic;

namespace Mozo.AppMaestro.Interface.Service
{
    public interface IUbigeoService
    {
        UbigeoModel GetById(UbigeoModel c);
        IEnumerable<UbigeoModel> GetAllDepartamento(UbigeoModel c);
        IEnumerable<UbigeoModel> GetAllProvincia(UbigeoModel c);

        IEnumerable<UbigeoModel> GetAllDistrito(UbigeoModel c);

    }
}
