using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.Model.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Mozo.Model;
using Mozo.Entity;
using Mozo.Comun.Helper.Global;

namespace Mozo.AppMaestro.Service
{
    public class PersonaService : IPersonaService
    {
        private IUnitOfWorkPersona _unitOfWork;

        public PersonaService(IUnitOfWorkPersona unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(PersonaModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PersonaMapper.Map(c));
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

        public int Update(PersonaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(PersonaMapper.Map(c));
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


        public int UpdateState(PersonaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(PersonaMapper.Map(c));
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
        public int Delete(PersonaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(PersonaMapper.Map(c));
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


        public IEnumerable<PersonaModel> GetAll(PersonaModel c)
        {
            var result = _unitOfWork.GetAll(PersonaMapper.Map(c));
            //result.OrderByDescending(s => s.NuOrden);
            return result.Select(PersonaMapper.Map);
        }

        public IEnumerable<PersonaModel> GetAllModal(PersonaModel c)
        {
            var result = _unitOfWork.GetAllModal(PersonaMapper.Map(c));
            //result.OrderByDescending(s => s.NuOrden);
            return result.Select(PersonaMapper.Map);
        }
        public PersonaModel GetById(PersonaModel c)
        {
            var result = _unitOfWork.GetById(PersonaMapper.Map(c));
            return PersonaMapper.Map(result);
        }

        public PersonaModel GetRepeat(PersonaModel c)
        {
            var result = _unitOfWork.GetRepeat(PersonaMapper.Map(c));
            return PersonaMapper.Map(result);
        }

        public IEnumerable<PersonaModel> GetAllActivo(PersonaModel c)
        {
            var result = _unitOfWork.GetAllActivo(PersonaMapper.Map(c));
            //result.OrderByDescending(s => s.NuOrden);
            return result.Select(PersonaMapper.Map);
        }




        public int UpdateArchivo(PersonaModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateArchivo(PersonaMapper.Map(c));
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

        public ArchivoModel GetByIdArchivo(PersonaModel c)
        {
            ArchivoEntity result = _unitOfWork.GetByIdArchivo(PersonaMapper.Map(c));
            return result.Mapper<ArchivoModel>();
        }


        //Fin Destruir Objetos
    }
}