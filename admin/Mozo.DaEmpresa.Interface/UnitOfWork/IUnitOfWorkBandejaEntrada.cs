using Mozo.Entity.Empresa;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.DaEmpresa.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkBandejaEntrada : IUnitOfWork
    {
        int Delete(BandejaEntradaEntity c);
        int UpdateState(BandejaEntradaEntity c);
        int UpdateFavorito(BandejaEntradaEntity c);
        BandejaEntradaEntity GetById(BandejaEntradaEntity c);
        IEnumerable<BandejaEntradaEntity> GetAll(BandejaEntradaEntity c);

        int GetQtUnRead(BandejaEntradaEntity c);
    }
}