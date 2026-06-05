using Mozo.AppSoporte.Interface.Service;
using Mozo.AppSoporte.Mappers;
using Mozo.Model.Soporte;
using Mozo.DaSoporte.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppSoporte.Service
{
    public class EstadisticaService : IEstadisticaService
    {
        private IUnitOfWorkEstadistica _unitOfWork;

        public EstadisticaService(IUnitOfWorkEstadistica unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public IEnumerable<SoporteModel> GetAllQtDuracion(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtDuracion(SoporteMapper.Map(c));         
            return result.Select(SoporteMapper.Map);
        }

        public IEnumerable<SoporteModel> GetAllQtClasificacion(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtClasificacion(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
        public IEnumerable<SoporteModel> GetAllQtArea(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtArea(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }

        public IEnumerable<SoporteModel> GetAllQtEstado(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtEstado(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
        public IEnumerable<SoporteModel> GetAllQtTipoSoporte(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtTipoSoporte(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
        public IEnumerable<SoporteModel> GetAllQtDia(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtDia(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
        public IEnumerable<SoporteModel> GetAllQtProblema(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtProblema(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
        public IEnumerable<SoporteModel> GetAllQtProblemaNulo(SoporteModel c)
        {
            var result = _unitOfWork.GetAllQtProblemaNulo(SoporteMapper.Map(c));
            return result.Select(SoporteMapper.Map);
        }
    }
}