using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.Model.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppMaestro.Service
{
    public class TipoService : ITipoService
    {
        private IUnitOfWorkTipo _unitOfWork;

        public TipoService(IUnitOfWorkTipo unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(TipoModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(TipoMapper.Map(c));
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

        public int Update(TipoModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(TipoMapper.Map(c));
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

        public int UpdateState(TipoModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(TipoMapper.Map(c));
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

        public int Delete(TipoModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(TipoMapper.Map(c));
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

        public IEnumerable<TipoModel> GetAll(TipoModel c)
        {
            var result = _unitOfWork.GetAll(TipoMapper.Map(c));
            //  r.Sort(new Sorter<BeTipo>("NuOrden ASC"));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(TipoMapper.Map);
        }

        public IEnumerable<TipoModel> GetAllActivo(TipoModel c)
        {
            var result = _unitOfWork.GetAllActivo(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(TipoMapper.Map);
        }

        public IEnumerable<TipoModel> GetAllHijoActivo(TipoModel c)
        {
            var result = _unitOfWork.GetAllHijoActivo(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden).ThenBy(s => s.NoTipo).ThenBy(s => s.NuSubOrden);
            return result.Select(TipoMapper.Map);
        }
        public IEnumerable<TipoModel> GetAllHijoActivoXGrupo(TipoModel c)
        {
            var result = _unitOfWork.GetAllHijoActivoXGrupo(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden).ThenBy(s => s.NoTipo).ThenBy(s => s.NuSubOrden);
            return result.Select(TipoMapper.Map);
        }

        public IEnumerable<TipoModel> GetAllGrupo(TipoModel c)
        {
            var result = _unitOfWork.GetAllGrupo(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(TipoMapper.Map);
        }

        public IEnumerable<TipoModel> GetAllHijo(TipoModel c)
        {
            var result = _unitOfWork.GetAllHijo(TipoMapper.Map(c));
            result = result.OrderBy(s => s.NuOrden);
            return result.Select(TipoMapper.Map);
        }

        public TipoModel GetById(TipoModel c)
        {
            var result = _unitOfWork.GetById(TipoMapper.Map(c));
            return TipoMapper.Map(result);
        }

        public TipoModel GetByIdGrupo(TipoModel c)
        {
            var result = _unitOfWork.GetByIdGrupo(TipoMapper.Map(c));
            return TipoMapper.Map(result);
        }


        public int UpdateDefault(TipoModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateDefault(TipoMapper.Map(c));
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

        public TipoModel GetPorDefecto(TipoModel c)
        {
            var result = _unitOfWork.GetPorDefecto(TipoMapper.Map(c));
            return TipoMapper.Map(result);
        }



        public IEnumerable<TipoModel> LoginGet(TipoModel c)
        {
            var result = _unitOfWork.LoginGet(TipoMapper.Map(c));
            return result.Select(TipoMapper.Map);
        }




    }
}