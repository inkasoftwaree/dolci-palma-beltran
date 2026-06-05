using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mozo.Api.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model;
using System.IO;
using System.Net.Http;


namespace Mozo.Api.Controllers
{
   
    [Route("[controller]")]
    public class UploadApiController : BaseApiController
    {
        //public CtlUploadApiController(IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        //{ }

        [AllowAnonymous]
        [HttpPost()]
        [Route("[action]")]
        public IActionResult Reset()
        {
            FileMergeModel.Instance.RemoveAll();
            return new JsonResult(new
            {
                success = true,          
            });
        }

        [AllowAnonymous]
        [HttpPost()]
        [Route("[action]")]
        public IActionResult Carga()
        {
            IFormFile FileDataContent = HttpContext.Request.Form.Files[0];
            //if (FileDataContent != null && FileDataContent.ContentLength > 0)
            if (FileDataContent != null && FileDataContent.Length > 0)
            {
                Stream stream = FileDataContent.OpenReadStream();// .InputStream;
                string UploadPath = EnuCommon.RutaCarpetaTemporal();

                string TxNombreArchivo = Path.GetFileName(FileDataContent.FileName);
                Directory.CreateDirectory(UploadPath);
                string path = Path.Combine(UploadPath, TxNombreArchivo);
                try
                {
                    if (System.IO.File.Exists(path))
                        System.IO.File.Delete(path);


                    using (FileStream fileStream = System.IO.File.Create(path))
                    {
                        stream.CopyTo(fileStream);
                    }


                    stream.Close();
                    stream = null;

                    UploadModel UT = new UploadModel();
                    bool res = UT.MergeFile(path);
                    if (res == true)
                    {
                        ArchivoModel Archivo = new ArchivoModel();
                        Archivo.NoRutaCompleta = UT.baseFileName; UT.baseFileName = null;
                        Archivo.SetArchivoNombreExtension();

                        return new JsonResult(new
                        {
                            success = true,                
                            ArchivoNombre = Archivo.NoArchivo,
                            ArchivoExtension = Archivo.NoExtension
                        });
                    }
                }
                catch (IOException ex)
                {
                    throw ex;
                }
            }

            return new JsonResult(new
            {
                success = false
            });

        }

        [AllowAnonymous]
        [HttpGet]
        [Route("[action]")]
        public IActionResult GetByAttributeArchivo([FromQuery] ArchivoModel c)
        {
            return new JsonResult(new
            {
                data = c.SetArchivoNombreExtension(),
                success = true,
            });
        }




    }





}