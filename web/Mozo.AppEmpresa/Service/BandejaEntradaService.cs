using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.BlEmpresa.Model;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using System;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15-04-2020	Created
///</history>
namespace Mozo.AppEmpresa.Service
{
    public class BandejaEntradaService : IBandejaEntradaService
    {
        private readonly IUnitOfWorkBandejaEntrada _unitOfWork;

        public BandejaEntradaService(IUnitOfWorkBandejaEntrada unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        public int Insert(BandejaEntradaModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(BandejaEntradaMapper.Map(c));
                if (result > 0)
                {
                    _unitOfWork.Commit();
                }
                else
                {
                    _unitOfWork.Rollback();
                }
            }
            catch (Exception)
            {
                _unitOfWork.Rollback();
            }
            return result;
        }




    }
}