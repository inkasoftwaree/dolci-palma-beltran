using Mozo.AppEmpresa.Interface.Service;
using Mozo.AppEmpresa.Mappers;
using Mozo.Model.Empresa;
using Mozo.DaEmpresa.Interface.UnitOfWork;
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
    public class HorarioService : IHorarioService
    {
        private readonly IUnitOfWorkHorario _unitOfWork;

        public HorarioService(IUnitOfWorkHorario unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<HorarioModel> GetAll(HorarioModel c)
        {
            var result = _unitOfWork.GetAll(HorarioMapper.Map(c));
            return result.Select(HorarioMapper.Map);
        }

        public HorarioModel GetById(HorarioModel c)
        {
            var result = _unitOfWork.GetById(HorarioMapper.Map(c));
            return HorarioMapper.Map(result);
        }

        public int Insert(HorarioModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(HorarioMapper.Map(c));
                if (result > 0)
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
            return result;
        }

        public int Delete(HorarioModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(HorarioMapper.Map(c));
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

        public int Update(HorarioModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(HorarioMapper.Map(c));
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

    }
}