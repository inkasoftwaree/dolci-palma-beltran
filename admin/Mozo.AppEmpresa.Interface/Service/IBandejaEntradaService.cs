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
    public interface IBandejaEntradaService
    {
        int Delete(BandejaEntradaModel c);
        int UpdateState(BandejaEntradaModel c);
        int UpdateFavorito(BandejaEntradaModel c);

        BandejaEntradaModel GetById(BandejaEntradaModel c);
        IEnumerable<BandejaEntradaModel> GetAll(BandejaEntradaModel c);

        int GetQtUnRead(BandejaEntradaModel c);
    }
}