using Mozo.AppMaestro.Interface.Service;
using Mozo.AppMaestro.Mappers;
using Mozo.Model.Maestro;
using Mozo.DaMaestro.Interface.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18-04-2020	Created
///</history>
namespace Mozo.AppMaestro.Service
{
    public class TipoPersonaService : ITipoPersonaService
    {
        private readonly IUnitOfWorkTipoPersona _unitOfWork;

        public TipoPersonaService(IUnitOfWorkTipoPersona unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //public IEnumerable<TipoPersonaModel> GetAll(TipoPersonaModel c)
        //{                       
        //    var result = _unitOfWork.GetAll(TipoPersonaMapper.Map(c));
        //    return result.Select(TipoPersonaMapper.Map);
        //}

        public IEnumerable<TipoPersonaModel> GetAllByEmpresaActive(TipoPersonaModel c)
        {
            var result = _unitOfWork.GetAllByEmpresaActive(TipoPersonaMapper.Map(c));
            return result.Select(TipoPersonaMapper.Map);
        }

        public IEnumerable<TipoPersonaModel> GetAllByModuloActive(TipoPersonaModel c)
        {
            var result = _unitOfWork.GetAllByModuloActive(TipoPersonaMapper.Map(c));
            return result.Select(TipoPersonaMapper.Map);
        }
        public IEnumerable<TipoPersonaModel> GetAllByEmpresa(TipoPersonaModel c)
        {
            var result = _unitOfWork.GetAllByEmpresa(TipoPersonaMapper.Map(c));
            return result.Select(TipoPersonaMapper.Map);
        }

        //public IEnumerable<TipoPersonaModel> GetAllEmpresaTipoPersona(TipoPersonaModel c)
        //{
        //    var result = _unitOfWork.GetAllEmpresaTipoPersona(TipoPersonaMapper.Map(c));
        //    return result.Select(TipoPersonaMapper.Map);
        //}

        //public TipoPersonaModel GetById(TipoPersonaModel c)
        //{
        //    var result = _unitOfWork.GetById(TipoPersonaMapper.Map(c));
        //    return TipoPersonaMapper.Map(result);
        //}


        public int InsertAndUpdate(TipoPersonaModel c)
        {
            var rows = default(int);
            try
            {
                _unitOfWork.BeginTransaction();
                rows = _unitOfWork.InsertAndUpdate(TipoPersonaMapper.Map(c));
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

    }
}