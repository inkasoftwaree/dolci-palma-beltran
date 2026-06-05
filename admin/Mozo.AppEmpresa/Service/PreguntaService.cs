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
    public class PreguntaService : IPreguntaService
    {
        private readonly IUnitOfWorkPregunta _unitOfWork;

        public PreguntaService(IUnitOfWorkPregunta unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<PreguntaModel> GetAll(PreguntaModel c)
        {
            var result = _unitOfWork.GetAll(PreguntaMapper.Map(c));
            return result.Select(PreguntaMapper.Map);
        }

        public PreguntaModel GetById(PreguntaModel c)
        {
            var result = _unitOfWork.GetById(PreguntaMapper.Map(c));
            return PreguntaMapper.Map(result);
        }

        public int Insert(PreguntaModel c)
        {
            var result = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PreguntaMapper.Map(c));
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

        public int Delete(PreguntaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(PreguntaMapper.Map(c));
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

        public int Update(PreguntaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(PreguntaMapper.Map(c));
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