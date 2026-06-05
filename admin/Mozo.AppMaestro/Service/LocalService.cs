using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.DaMaestro.Interface.UnitOfWork;
using Mozo.Model.Maestro;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Mozo.AppMaestro.Service
{
    public class LocalService : ILocalService
    {
        private IUnitOfWorkLocal _unitOfWork;

        public LocalService(IUnitOfWorkLocal unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public int Insert(LocalModel c)
        {
            int result = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(LocalMapper.Map(c));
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

        public int Update(LocalModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(LocalMapper.Map(c));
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

        public int UpdateState(LocalModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.UpdateState(LocalMapper.Map(c));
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

        public int Delete(LocalModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Delete(LocalMapper.Map(c));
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

        public IEnumerable<LocalModel> GetAll(LocalModel c)
        {
            var result = _unitOfWork.GetAll(LocalMapper.Map(c));
            //  r.Sort(new Sorter<BeTipo>("NuOrden ASC"));
            result.OrderByDescending(s => s.NoLocal);
            return result.Select(LocalMapper.Map);
        }

        public IEnumerable<LocalModel> GetAllActivo(LocalModel c)
        {
            var result = _unitOfWork.GetAllActivo(LocalMapper.Map(c));
            result.OrderByDescending(s => s.NoLocal);
            return result.Select(LocalMapper.Map);
        }


        public LocalModel GetById(LocalModel c)
        {
            var result = _unitOfWork.GetById(LocalMapper.Map(c));
            return LocalMapper.Map(result);
        }








        //public List<SelectListItem> GetsActivo2()
        //       {
        //           List<SelectListItem> r = new List<SelectListItem>();
        //           SqlConnection cn = new SqlConnection(NoCadenaConexion);
        //           SqlDataReader dr = null;
        //           try
        //           {
        //               dr = data.GetsActivo(cn);
        //               while (dr.Read())
        //               {
        //                   SelectListItem i = new SelectListItem();
        //                   i.Value = dr.Text("CoLocal");
        //                   i.Text = dr.Text("NoLocal");
        //                   r.Add(i);
        //               }
        //               return r;
        //           }
        //           catch (Exception ex ex)
        //           {
        //               throw ex;
        //           }
        //           finally
        //           {
        //               pCloseDR(cn, dr);
        //           }
        //       }

    }
}