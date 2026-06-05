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
    public partial class PaginaService : IPaginaService
    {
        private IUnitOfWorkPagina _unitOfWork;

        public PaginaService(IUnitOfWorkPagina unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(PaginaModel c)
        {

            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PaginaMapper.Map(c));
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
                _unitOfWork.Rollback();
                throw ex;
            }
            return result;
        }

        public int Update(PaginaModel c)
        {

            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Update(PaginaMapper.Map(c));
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
                _unitOfWork.Rollback();
                throw ex;
            }
            return result;
        }

        public int UpdateState(PaginaModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateState(PaginaMapper.Map(c));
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
                _unitOfWork.Rollback();
                throw ex;
            }
            return result;
        }

        public int Delete(PaginaModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Delete(PaginaMapper.Map(c));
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
                _unitOfWork.Rollback();
                throw ex;
            }
            return result;
        }

        public PaginaModel GetById(PaginaModel c)
        {
            var result = _unitOfWork.GetById(PaginaMapper.Map(c));
            return PaginaMapper.Map(result);
        }




        public IEnumerable<PaginaModel> GetAllPagina(PaginaModel c)
        {
            var result = _unitOfWork.GetAllPagina(PaginaMapper.Map(c));
            return result.Select(PaginaMapper.Map);
        }


        public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotante(PaginaFlotanteModel c)
        {
            var result = _unitOfWork.GetAllPaginaFlotante(PaginaFlotanteMapper.Map(c));
            return result.Select(PaginaFlotanteMapper.Map);
        }


        public IEnumerable<SubPaginaModel> GetAllSubPagina(SubPaginaModel c)
        {
            var result = _unitOfWork.GetAllSubPagina(SubPaginaMapper.Map(c));
            return result.Select(SubPaginaMapper.Map);
        }

        public IEnumerable<ServicioWebModel> GetAllServicioWeb(ServicioWebModel c)
        {
            var result = _unitOfWork.GetAllServicioWeb(ServicioWebMapper.Map(c));
            return result.Select(ServicioWebMapper.Map);
        }












        public IEnumerable<PaginaModel> GetAllPaginaActivo(PaginaModel c)
        {
            var result = _unitOfWork.GetAllPaginaActivo(PaginaMapper.Map(c));
            return result.Select(PaginaMapper.Map);
        }


        public IEnumerable<PaginaFlotanteModel> GetAllPaginaFlotanteActivo(PaginaFlotanteModel c)
        {
            var result = _unitOfWork.GetAllPaginaFlotanteActivo(PaginaFlotanteMapper.Map(c));
            return result.Select(PaginaFlotanteMapper.Map);
        }


        public IEnumerable<SubPaginaModel> GetAllSubPaginaActivo(SubPaginaModel c)
        {
            var result = _unitOfWork.GetAllSubPaginaActivo(SubPaginaMapper.Map(c));
            return result.Select(SubPaginaMapper.Map);
        }

        public IEnumerable<ServicioWebModel> GetAllServicioWebActivo(ServicioWebModel c)
        {
            var result = _unitOfWork.GetAllServicioWebActivo(ServicioWebMapper.Map(c));
            return result.Select(ServicioWebMapper.Map);
        }













    }
}