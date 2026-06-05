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
    public class ReporteService : IReporteService
    {
        private IUnitOfWorkReporte _unitOfWork;

        public ReporteService(IUnitOfWorkReporte unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }



        public IEnumerable<SoporteModel> GetAllXls(SoporteModel c)
        {
            var result = _unitOfWork.GetAllXls(SoporteMapper.Map(c));         
            return result.Select(SoporteMapper.Map);
        }

    
    }
}