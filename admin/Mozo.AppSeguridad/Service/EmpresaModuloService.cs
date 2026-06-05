using Mozo.AppSeguridad.Interface.Service;
using Mozo.AppSeguridad.Mappers;
using Mozo.Model.Seguridad;
using Mozo.DaSeguridad.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;              
using System.Linq;

namespace Mozo.AppSeguridad.Service
{
    public class EmpresaModuloService : IEmpresaModuloService
    {
        private IUnitOfWorkEmpresaModulo _unitOfWork;

        public EmpresaModuloService(IUnitOfWorkEmpresaModulo unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public int Update(EmpresaModuloModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(EmpresaModuloMapper.Map(c));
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
                _unitOfWork.Rollback();
                throw ex;
            }
            return rows;
        }





        public IEnumerable<EmpresaModuloModel> GetAll(EmpresaModuloModel c)
        {
            var result = _unitOfWork.GetAll(EmpresaModuloMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(EmpresaModuloMapper.Map);


        }

        public IEnumerable<EmpresaModuloModel> GetAllActivo(EmpresaModuloModel c)
        {
            var result = _unitOfWork.GetAllActivo(EmpresaModuloMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(EmpresaModuloMapper.Map);


        }







    }
}