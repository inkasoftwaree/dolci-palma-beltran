using Mozo.Entity;
using Mozo.Entity.Boga;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.DaBoga.Interface.UnitOfWork
{
    public partial interface IUnitOfWorkDocumento : IUnitOfWork
    {
        int Insert(DocumentoEntity c);
        int Update(DocumentoEntity c);

        int Delete(DocumentoEntity c);

        DocumentoEntity GetById(DocumentoEntity c);
        IEnumerable<DocumentoEntity> GetAll(DocumentoEntity c);

        int UpdateState(DocumentoEntity c);
        int UpdateArchivo(DocumentoEntity c);
        ArchivoEntity GetByIdArchivo(DocumentoEntity c);

        int GetLastDocumento(DocumentoEntity c);


    }
}