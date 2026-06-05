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
    public partial class ModuloUsuarioService : IModuloUsuarioService
    {
        private IUnitOfWorkModuloUsuario _unitOfWork;

        public ModuloUsuarioService(IUnitOfWorkModuloUsuario unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(ModuloUsuarioModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(ModuloUsuarioMapper.Map(c));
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
        public int Update(ModuloUsuarioModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Update(ModuloUsuarioMapper.Map(c));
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

        public int UpdateConfiguracion(ModuloUsuarioModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateConfiguracion(ModuloUsuarioMapper.Map(c));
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
        public int Delete(ModuloUsuarioModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Delete(ModuloUsuarioMapper.Map(c));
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

        public IEnumerable<ModuloUsuarioModel> GetAllModulo(ModuloUsuarioModel c)
        {
            var result = _unitOfWork.GetAllModulo(ModuloUsuarioMapper.Map(c));
            return result.Select(ModuloUsuarioMapper.Map);
        }

        public IEnumerable<ModuloUsuarioModel> GetAllPersona(ModuloUsuarioModel c)
        {
            var result = _unitOfWork.GetAllPersona(ModuloUsuarioMapper.Map(c));
            return result.Select(ModuloUsuarioMapper.Map);
        }

        public ModuloUsuarioModel GetById(ModuloUsuarioModel c)
        {
            var result = _unitOfWork.GetById(ModuloUsuarioMapper.Map(c));
            return ModuloUsuarioMapper.Map(result);
        }



    }
}