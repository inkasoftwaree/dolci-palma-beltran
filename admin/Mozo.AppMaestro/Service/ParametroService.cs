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
    public class ParametroService : IParametroService
    {
        private IUnitOfWorkParametro _unitOfWork;

        public ParametroService(IUnitOfWorkParametro unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int Update(ParametroModel c)
        {
            int rows = 0;
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.Update(ParametroMapper.Map(c));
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

        public IEnumerable<ParametroModel> GetAll(ParametroModel c)
        {
            var result = _unitOfWork.GetAll(ParametroMapper.Map(c));
            result.OrderByDescending(s => s.NuOrden);
            return result.Select(ParametroMapper.Map);
        }


        public ParametroModel GetById(ParametroModel c)
        {
            var result = _unitOfWork.GetById(ParametroMapper.Map(c));
            return ParametroMapper.Map(result);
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