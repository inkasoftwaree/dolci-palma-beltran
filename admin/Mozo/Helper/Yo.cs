using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Filtro;
using System;
using System.Collections.Generic;
using System.Net.Http;
using Mozo.Model;

public static class Yo
{
    public static IConfiguration Configuration;

    //public static HttpClient ClientApi()
    //{
    //    var Client = new HttpClient();
    //    Client.BaseAddress = new Uri(UrlWebApi());
    //    return Client;
    //}

    public static string UrlWebApi()
    {
        return Configuration.GetSection("AppSettings").GetSection("UrlServicio").Value.Text();
    }
    private static IServiceProvider services;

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

    public static int? CoEmpresa { get { return GetCredential().CoEmpresa; } }
    public static int? CoPersona { get { return GetCredential().CoPersona; } }
    public static string NoUsuario { get { return GetCredential().NoUsuario; } }
    public static string NoPersona { get { return GetCredential().NoPersona; } }
    public static string NoApellidoP { get { return GetCredential().NoApellidoP; } }
    public static string NoApellidoM { get { return GetCredential().NoApellidoM; } }


    public static string NoEmpresa { get { return GetCredential().NoEmpresa; } }
    public static string NoCorreo { get { return GetCredential().NoCorreo; } }
    public static string NoCorreoClave { get { return GetCredential().NoCorreoClave; } }
    public static string NoTelefono { get { return GetCredential().NoTelefono; } }
    public static string NoCelular { get { return GetCredential().NoCelular; } }


    public static void AnadirMensaje(MensajeModel i)
    {
        List<MensajeModel> r = new List<MensajeModel>();
        byte[] Men;
        //if (HttpContext.Session.Get(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE) != null)
        //{
        //    r = HttpContext.Session.SesionGets<MensajeModel>(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE);
        //}
        if (Current.Session.TryGetValue(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE, out Men))
        {
            r = Men.ByteToListObject<MensajeModel>();
        }
        r.Add(i);
        Current.Session.SesionSet(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE, r);
    }
    public static GlobalSessionModel GetCredential()
    {
        return Current.Session.SesionGet<GlobalSessionModel>(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL);
        //return Current.Session.SesionGet<GlobalSessionModel>(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL); 
    }

    //public static void Yo(string Dato)
    //{
    //    //Current.Session.SetString(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Dato);
    //    Current.Session.SesionSet<string>(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Dato);
    //}

    public static void SetCredential(GlobalSessionModel c)
    {       
        Current.Session.SesionSet(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, c);
        //string TxToken = UtilityJwt.GenerateToken(c);
        //SetToken(TxToken);
    }

    public static void SetToken(GlobalTokenModel c)
    {
        Current.Session.SesionSet(EnuCommon.GLOBAL_NAME_SESSION_TOKEN, c);
    }

    public static GlobalTokenModel GetToken()
    {
        return Current.Session.SesionGet<GlobalTokenModel>(EnuCommon.GLOBAL_NAME_SESSION_TOKEN);

       // return Current.Session.SesionGet<string>(EnuCommon.GLOBAL_NAME_SESSION_TOKEN);
    }

    public static GlobalTokenModel GetRefreshToken()
    {
        return Current.Session.SesionGet<GlobalTokenModel>(EnuCommon.GLOBAL_NAME_SESSION_TOKEN);

        // return Current.Session.SesionGet<string>(EnuCommon.GLOBAL_NAME_SESSION_TOKEN);
    }

    public static void SetMenu(GlobalMenuModel Menu)
    {
        Current.Session.SesionSet(EnuCommon.GLOBAL_NAME_SESSION_MENU, Menu);
    }

    public static GlobalMenuModel GetMenu()
    {
        return Current.Session.SesionGet<GlobalMenuModel>(EnuCommon.GLOBAL_NAME_SESSION_MENU);
    }


    public static bool FindPage(string NoArea, string NoControlador, string NoAccion)
    {
        NoArea = NoArea.Minuscula();
        NoControlador = NoControlador.Minuscula();
        NoAccion = NoAccion.Minuscula();

        GlobalMenuModel SessionMenu = GetMenu();

        bool Fl = false;

        foreach (ModuloUsuarioModel ModuloUsuario in SessionMenu.ModuloUsuarioCol)
        {
            foreach (MenuModel Menu in ModuloUsuario.MenuCol)
            {
                PaginaModel TmpPagina = Menu.PaginalCol.AsNotNull().Find(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                if (TmpPagina != null)
                {
                    Fl = true;
                }
                else
                {
                    foreach (PaginaModel Pagina in Menu.PaginalCol)
                    {
                        PaginaFlotanteModel TmpPaginaFlotante = Pagina.PaginaFlotanteCol.AsNotNull().Find(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                        if (TmpPaginaFlotante != null)
                        {
                            Fl = true;
                        }
                        ServicioWebModel TmpServicioWeb = Pagina.ServicioWebCol.AsNotNull().Find(x => x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                        if (TmpServicioWeb != null)
                        {
                            Fl = true;
                        }

                        SubPaginaModel TmpSubPagina = Pagina.SubPaginaCol.AsNotNull().Find(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                        if (TmpPagina != null)
                        {
                            Fl = true;
                        }
                        else
                        {
                            foreach (SubPaginaModel SubPagina in Pagina.SubPaginaCol.AsNotNull())
                            {
                                PaginaFlotanteModel TmpSubPaginaFlotante = SubPagina.PaginaFlotanteCol.AsNotNull().Find(x => x.NoArea.Minuscula() == NoArea && x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                                if (TmpSubPaginaFlotante != null)
                                {
                                    Fl = true;
                                }
                                ServicioWebModel TmpSubServicioWeb = SubPagina.ServicioWebCol.AsNotNull().Find(x => x.NoControlador.Minuscula() == NoControlador && (x.NoAccion.Minuscula() == NoAccion || x.NoParametro == "*"));
                                if (TmpSubServicioWeb != null)
                                {
                                    Fl = true;
                                }
                            }
                        }
                   }
                }
            }
        }
        return Fl;
    }
    public static void SetPaginaActual(PaginaModel c, SubPaginaModel d)
    {
        if (c != null)
        {
            GlobalMenuModel SessionMenu = GetMenu();
            SessionMenu.PaginaSeleccionada = c;
            SessionMenu.SubPaginaSeleccionada = d;
            SetMenu(SessionMenu);
        }
    }

}


