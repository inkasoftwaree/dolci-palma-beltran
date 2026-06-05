using Mozo.DaEmpresa.Interface.Entity;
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
        int Insert(BandejaEntradaEntity c);      

    }
}