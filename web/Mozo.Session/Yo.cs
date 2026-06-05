using Microsoft.AspNetCore.Http;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Text.Json.Serialization;
public static class Yoo
{
    static IServiceProvider services = null;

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

    public static string NoTelefono { get { return Yo().NoTelefono; } }
    public static string NoCelular { get { return Yo().NoCelular; } }

    public static string NoUrl { get { return Yo().NoUrl; } }


    public static string NoUrlFacebook { get { return Yo().NoUrlFacebook; } }
    public static string NoUrlTwitter { get { return Yo().NoUrlTwitter; } }
    public static string NoUrlYoutube { get { return Yo().NoUrlYoutube; } }
    public static string NoUrlLinkedLn { get { return Yo().NoUrlLinkedLn; } }


    public static SessionModel Yo()
    {
        SessionModel i = Current.Session.SesionGet<SessionModel>(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL); //new BeGlobalSession();// HttpC.HttpContext.Session.SesionGet<BeGlobalSession>(CO_Constante.VariableGlobalSession);
        if (i != null)
        { return i; }
        else
        { return null; }
    }

    public static void Yo(string Dato)
    {
        Current.Session.SetString(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Dato);
    }

    public static void Yo(SessionModel c)
    {
        string Dato = c.Serializar();
        Current.Session.SetString(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Dato);
    }


}

[Serializable()]
public partial class SessionModel
{
    [JsonPropertyName("CoEmpresa")] public int? CoEmpresa { get; set; }
    [JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }
    [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
    [JsonPropertyName("NoCelular")] public string NoCelular { get; set; }


    [JsonPropertyName("NoUrl")] public string NoUrl { get; set; }
    [JsonPropertyName("NoUrlFacebook")] public string NoUrlFacebook { get; set; }
    [JsonPropertyName("NoUrlTwitter")] public string NoUrlTwitter { get; set; }
    [JsonPropertyName("NoUrlYoutube")] public string NoUrlYoutube { get; set; }
    [JsonPropertyName("NoUrlLinkedLn")] public string NoUrlLinkedLn { get; set; }


}


