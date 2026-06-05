using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Helper;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Mozo.Model.Maestro;
using Mozo.Model;
using Microsoft.Extensions.Caching.Memory;

namespace Mozo.Controllers
{
    //[Authorize]
    // [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    //[AllowAnonymous]
    public class AccountController : BaseController
    {
        private readonly IMemoryCache _cache;
        public AccountController(
            //IPathProvider pathProvider
            IHttpClientFactory _httpClientFactory
            , IMemoryCache cache) : base(_httpClientFactory)
        {
            _cache = cache;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Login(PermisoModel c)
        {
            //GlobalSessionModel SessionModel = Yo.GetCredential();
            if (c.NoUsuario.EsNulo() || c.NoClave.EsNulo())
            {
                msgAdvertencia("Ingrese datos del usuario.");
            }
            else
            {
                c.FlRegistraIngreso = 1;
                GlobalTokenModel TokenModel = await OneAsync<GlobalTokenModel>("AccountApi/GetToken" , c,  Security.Anonymous);
                if (TokenModel != null)
                {
                    Yo.SetToken(TokenModel);
                    GlobalSessionModel GlobalSession = await OneAsync<GlobalSessionModel>("AccountApi/GetById" , new PermisoModel());
                    if (GlobalSession != null)
                    {
                        Yo.SetCredential(GlobalSession);
                        GlobalMenuModel MenuModel = new GlobalMenuModel();
                        //IEnumerable<MenuModel>
                        MenuModel.ModuloUsuarioCol = await ListAsync<List<ModuloUsuarioModel>>("Cuenta/MenuApi/GetAllModulo" , new ModuloUsuarioModel() { CoEmpresa = GlobalSession.CoEmpresa, CoPersona = GlobalSession.CoPersona });
                        if (MenuModel.ModuloUsuarioCol != null)
                        {
                            Yo.SetMenu(MenuModel);

                            return RedirectToAction("Index", "Home", new { area = "" });

                            //return RedirectToAction(Url2.Get("Index","Home"));
                        }
                        else
                        {
                            Yo.AnadirMensaje(GetMensaje());
                        }

                    }
                    else
                    {
                        Yo.AnadirMensaje(GetMensaje());
                    }
                }
                else
                {
                    Yo.AnadirMensaje(GetMensaje());
                }
            }
            //HttpContext.Session.Clear();
            ViewBag.FlAdmin = false;
            
            
            ViewBag.EmpresaCol = await Maestro_Empresa_GetAllActivo(_cache);
            return View(c);
        }




        [AllowAnonymous]
        public IActionResult LoginAdmin(PermisoModel c)
        {
            //HttpContext.Session.Clear();               
            ViewBag.FlAdmin = true;
            return View("Login", c);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Registro(PersonaModel c)
        {
            EmpresaModel Empresa = await OneAsync<EmpresaModel>("Maestro/Empresa/GetById" , new EmpresaModel() { CoEmpresa = c.CoEmpresa });

            GlobalSessionModel Sesion = new GlobalSessionModel();
            Sesion.CoPersona = EnuCommon.GLOBAL_ID_USER_EXTERNAL;
            Sesion.CoEmpresa = Empresa.CoEmpresa;
            //Sesion.NoEmpresa = Empresa.NoEmpresa;
            //Sesion.NoCorreo = Empresa.NoCorreo;
            //Sesion.NoCelular = Empresa.NoCelular.Trim() + " ";
            //Sesion.NoTelefono = Empresa.NoTelefono.Trim() + " ";
            //Sesion.NoCorreoClave = Empresa.NoCorreoClave;
            Yo.SetCredential(Sesion);

            ViewBag.TipoDocumentoCol = await Maestro_TipoGeneral_GetAllActivo(_cache,new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.TipoDocumento },null, 1);
            ViewBag.DepartamentoCol = await Maestro_Ubigeo_GetAllDepartamento(_cache);
            ViewBag.ProvinciaCol = await Maestro_Ubigeo_GetAllProvincia(_cache, new UbigeoModel() { CoDepartamento = c.CoDepartamento });
            ViewBag.DistritoCol = await Maestro_Ubigeo_GetAllDistrito(_cache, new UbigeoModel() { CoDepartamento = c.CoDepartamento, CoProvincia = c.CoProvincia });
            return View(c);
        }


        [AllowAnonymous]
        public ActionResult RecobraClave(PersonaModel c)
        {
            return View(c);
        }

        [AllowAnonymous]
        public ActionResult NoAcceso()
        {
            return View();
        }

        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            string res = await OneAsync<string>("AccountApi/CloseToken", new PermisoModel(), Method.Post);
            HttpContext.Session.Clear();
            return View();
        }

        [AllowAnonymous]
        public IActionResult Error(MensajeModel c)
        {
            return View(c);
           
        }


    }





}
