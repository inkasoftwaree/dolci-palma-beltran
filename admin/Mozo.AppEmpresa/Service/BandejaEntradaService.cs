using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.DaEmpresa.Interface.UnitOfWork;
using Mozo.Model.Empresa;
using System;
using System.Collections.Generic;
using System.Linq;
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

        public IEnumerable<BandejaEntradaModel> GetAll(BandejaEntradaModel c)
        {
            var result = _unitOfWork.GetAll(BandejaEntradaMapper.Map(c));
            return result.Select(BandejaEntradaMapper.Map);
        }

        public BandejaEntradaModel GetById(BandejaEntradaModel c)
        {
            var result = _unitOfWork.GetById(BandejaEntradaMapper.Map(c));
            return BandejaEntradaMapper.Map(result);
        }

        public int Delete(BandejaEntradaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(BandejaEntradaMapper.Map(c));
                if (rows > 0)
                {
                    _unitOfWork.Commit();
                }
                else
                {
                    _unitOfWork.Rollback();
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback(); throw ex;
            }
            return rows;
        }

        public int UpdateState(BandejaEntradaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(BandejaEntradaMapper.Map(c));
                if (rows > 0)
                {
                    _unitOfWork.Commit();
                }
                else
                {
                    _unitOfWork.Rollback();
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback(); throw ex;
            }
            return rows;
        }
        public int UpdateFavorito(BandejaEntradaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateFavorito(BandejaEntradaMapper.Map(c));
                if (rows > 0)
                {
                    _unitOfWork.Commit();
                }
                else
                {
                    _unitOfWork.Rollback();
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Rollback(); throw ex;
            }
            return rows;
        }
        public int GetQtUnRead(BandejaEntradaModel c)
        {
            return _unitOfWork.GetQtUnRead(BandejaEntradaMapper.Map(c));
        }


    }
}