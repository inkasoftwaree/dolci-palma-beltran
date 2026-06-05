using Mozo.Model;
using Mozo.Model.Boga;
using System.Collections.Generic;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.AppBoga.Interface.Service
{
    public interface IDocumentoService
    {
        int Insert(DocumentoModel c);
        int Update(DocumentoModel c);
        int Delete(DocumentoModel c);
        DocumentoModel GetById(DocumentoModel c);
        IEnumerable<DocumentoModel> GetAll(DocumentoModel c);


        int UpdateState(DocumentoModel c);
        int UpdateArchivo(DocumentoModel c);
        ArchivoModel GetByIdArchivo(DocumentoModel c);

        int GetLastDocumento(DocumentoModel c);
    }
}