using Mozo.Entity.Maestro;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18-04-2020	Created
///</history>
namespace Mozo.DaMaestro.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkTipoPersona : IUnitOfWork
    {
        int InsertAndUpdate(TipoPersonaEntity c);
        //IEnumerable<TipoPersonaEntity> GetAll(TipoPersonaEntity c);
        IEnumerable<TipoPersonaEntity> GetAllByEmpresaActive(TipoPersonaEntity c);
        IEnumerable<TipoPersonaEntity> GetAllByModuloActive(TipoPersonaEntity c);

        IEnumerable<TipoPersonaEntity> GetAllByEmpresa(TipoPersonaEntity c);
        //TipoPersonaEntity GetById(TipoPersonaEntity c);

        //IEnumerable<TipoPersonaEntity> GetAllEmpresaTipoPersona(TipoPersonaEntity c);


    }
}