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
    public partial class MenuService : IMenuService
    {
        private IUnitOfWorkMenu _unitOfWork;

        public MenuService(IUnitOfWorkMenu unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Insert(MenuModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(MenuMapper.Map(c));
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


        public int Update(MenuModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Update(MenuMapper.Map(c));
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

        public int UpdateState(MenuModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.UpdateState(MenuMapper.Map(c));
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


        public int Delete(MenuModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Delete(MenuMapper.Map(c));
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


        public IEnumerable<MenuModel> GetAll(MenuModel c)
        {
            var result = _unitOfWork.GetAll(MenuMapper.Map(c));
            return result.Select(MenuMapper.Map);
        }
        public IEnumerable<MenuModel> GetAllActivo(MenuModel c)
        {
            var result = _unitOfWork.GetAllActivo(MenuMapper.Map(c));
            return result.Select(MenuMapper.Map);
        }



        public MenuModel GetById(MenuModel c)
        {
            var result = _unitOfWork.GetById(MenuMapper.Map(c));
            return MenuMapper.Map(result);
        }





    }
}