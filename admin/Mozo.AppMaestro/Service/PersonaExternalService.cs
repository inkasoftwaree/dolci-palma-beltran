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
    public class PersonaExternalService : IPersonaExternalService
    {
        private IUnitOfWorkPersonaExternal _unitOfWork;
        public PersonaExternalService(
            IUnitOfWorkPersonaExternal unitOfWork
        )
        {
            _unitOfWork = unitOfWork;
        }


        public int Insert(PersonaModel Persona, List<TelCorModel> TelCorCol, List<TipoPersonaModel> TipoPersonaCol)
        {
            int result = 0;
            try
            {
                Persona.CoUbigeo = string.Concat(Persona.CoDepartamento, Persona.CoProvincia, Persona.CoDistrito);

                //List<TelCorEntity> TelCorCol2 = new List<TelCorEntity>();
                //foreach(TelCorModel TelCor in TelCorCol)
                //{
                //    TelCorCol2.Add(TelCorMapper.Map(TelCor));
                //}

                //List<TipoPersonaEntity> TipoPersonaCol2 = new List<TipoPersonaEntity>();
                //foreach (TipoPersonaModel TipoPersona in TipoPersonaCol)
                //{
                //    TipoPersonaCol2.Add(TipoPersonaMapper.Map(TipoPersona));
                //}
                

                _unitOfWork.BeginTransaction();
                result = _unitOfWork.Insert(PersonaMapper.Map(Persona), TelCorCol.Select(TelCorMapper.Map).ToList(), TipoPersonaCol.Select(TipoPersonaMapper.Map).ToList());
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


    }

}