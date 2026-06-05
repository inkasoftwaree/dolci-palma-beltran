using Microsoft.AspNetCore.Http;
using Mozo.BlSeguridad.Model;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.DependencyInjection;
public static class Yoo
{

    static IServiceProvider services = null;

    /// <summary>
    /// Provides static access to the framework's services provider
    /// </summary>
    public static IServiceProvider Services
    {
        get { return services; }
        set
        {
            if (services != null)
            {
                throw new Exception("Can't set once a value has already been set.");
            }
            services = value;
        }
    }

    /// <summary>
    /// Provides static access to the current HttpContext
    /// </summary>
    public static HttpContext Current
    {
        get
        {
            IHttpContextAccessor httpContextAccessor = services.GetService(typeof(IHttpContextAccessor)) as IHttpContextAccessor;
            return httpContextAccessor?.HttpContext;
        }
    }

    public static int? CoEmpresa { get { return Yo().CoEmpresa; } }
    public static string NoEmpresa { get { return Yo().NoEmpresa; } }

    //[DataMember(EmitDefaultValue = false, Name = "CoEmpresa")] public int  { get; set; }

    //public static BeGlobalSession.Soporte { get { return Yo(). ; } }

  

    public static int? CoUsuario { get { return Yo().CoUsuario; } }
    public static string NoUsuario { get { return Yo().NoUsuario; } }
 
    //public static int? CoPerfil { get { return Yo().CoPerfil; } }
    
    public static string NoPersona { get { return Yo().NoPersona; } }
    public static string NoApellidoP { get { return Yo().NoApellidoP; } }
    public static string NoApellidoM { get { return Yo().NoApellidoM; } }
    public static string NoCorreo { get { return Yo().NoCorreo; } }
    public static string NoCorreoClave { get { return Yo().NoCorreoClave; } }
    public static string NoTelefono { get { return Yo().NoTelefono; } }
    public static string NoCelular { get { return Yo().NoCelular; } }


    //public static ModuloUsuarioModel Soporte { get { return Yo().Soporte; } }
    //public static IEnumerable<ModuloUsuarioModel> ModuloUsuarioCol { get { return Yo().ModuloUsuarioCol; } }
    //public static PaginaModel PaginaSeleccionada { get { return Yo().PaginaSeleccionada; } }
    //public static SubPaginaModel SubPaginaSeleccionada { get { return Yo().SubPaginaSeleccionada; } }

    //Parametros
    //public static string NoRazonSocial { get { return Yo().NoRazonSocial; } }
    //public static string NoSigla { get { return Yo().NoSigla; } }
    //public static decimal? PqIr2 { get { return Yo().PqIr; } }

    //public static string UrlBaseWebApi { get { return Yo().UrlBaseWebApi; } }

    public static void SetPaginaActual(PaginaModel c, SubPaginaModel d)
    {
        if (c != null)
        {
            GlobalSessionModel i = Current.Session.SesionGet<GlobalSessionModel>(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL);
            i.PaginaSeleccionada = c;
            i.SubPaginaSeleccionada = d;
            Yo(i);
        }
    }

    public static GlobalSessionModel Yo()
    {
        GlobalSessionModel i = Current.Session.SesionGet<GlobalSessionModel>(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL); //new BeGlobalSession();// HttpC.HttpContext.Session.SesionGet<BeGlobalSession>(CO_Constante.VariableGlobalSession);
        if (i != null)
        { return i; }
        else
        { return null; }
    }

    //public static void Yo(string Dato)
    //{
    //    //Current.Session.SetString(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Dato);
    //    Current.Session.SesionSet<string>(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Dato);
    //}

    public static void Yo(GlobalSessionModel c)
    {
        //string Dato = c.Serializa();
        //Current.Session.SetString(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Dato);
        Current.Session.SesionSet(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, c);
    }
    public static bool FindPage(string NoArea, string NoControlador, string NoAccion)
    {
        NoArea = NoArea.Minuscula();
        NoControlador = NoControlador.Minuscula();
        NoAccion = NoAccion.Minuscula();

        IEnumerable<ModuloUsuarioModel> _ModuloUsuarioCol = ModuloUsuarioCol;
        bool fl = false;
        foreach (ModuloUsuarioModel ModuloUsuario in _ModuloUsuarioCol)
        {
            foreach (MenuModel Menu in ModuloUsuario.MenuCol)
            {
                PaginaModel TmpPagina = Menu.PaginalCol.First(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                if (TmpPagina != null)
                {
                    fl = true;
                }
                else
                {
                    PaginaFlotanteModel tmpPaginaFlotante = Menu.PaginaFlotanteCol.First(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                    if (tmpPaginaFlotante != null)
                    {
                        fl = true;
                    }
                    else
                    {
                        //BeServicioWeb tmpServicioWeb = Menu.ServicioWebCol.Find(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                        // Solo en servicios web se valida el * en Accion+
                        ServicioWebModel tmpServicioWeb = Menu.ServicioWebCol.First(x => x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == "*"));
                        if (tmpServicioWeb != null)
                        {
                            fl = true;
                        }
                        else
                        {
                            foreach (PaginaModel Pagina in Menu.PaginalCol)
                            {
                                SubPaginaModel TmpSubPagina = Pagina.SubPaginaCol.First(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                                if (TmpSubPagina != null)
                                {
                                    fl = true;
                                }
                            }
                        }

                    }
                }
            }
        }
        return fl;
    }

}




//public class AsignaParametro2
//{

//    public BeGlobalSession Cargar(BeGlobalSession c)
//    {

//            BeParametros Parametro = new BeParametros();
//            Parametro.CoEmpresa = c.CoEmpresa;
//            IEnumerable<ParametroModel> r = null;
//            BeParametros i = null;
//            i = r.Find(x => x.NoCampo == "PqIr");
//            if (i != null)
//            {
//                c.PqIr = i.NoValor.Deci();
//            }

//            ConfigurationBuilder builder = new ConfigurationBuilder();
//            builder.SetBasePath(Directory.GetCurrentDirectory());
//            builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
//            IConfigurationRoot configuration = builder.Build();

//            IConfigurationSection d = configuration.GetSection("AppSettings");
//            c.UrlBaseWebApi = d.GetSection("UrlBaseWebApi").Value;

//            return c;



//    }


//    public class AppSettings
//    {
//        public string UrlBaseWebApi { get; set; }

//    }

//    //public static BeGlobalSession CargarParametros(BeGlobalSession c)
//    //{

//    //}

//}

