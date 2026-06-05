using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;

using System.Net;
using System.Net.Http;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;
using Mozo.Model;
using Mozo.Model.Maestro;
using System.IO;
using System.Collections;
using System.Linq;
using System.Reflection;

namespace Mozo.Helper
{
    public static class Method
    {
        public static int Get { get { return 1; } }
        public static int Post { get { return 2; } }
    }
    public static class Security
    {
        public static int Token = 1;
        public static int Anonymous = 2;        
    }

    public interface IHttpClientFactory2
    {
        Task<T> OneAsync<T>(string NoUrl, object Model,  int Security = 1);

        Task<T> ListAsync<T>(string NoUrl, object Model, int Security = 1);

        Task<T> PostAsync<T>(string NoUrl, object Model,  int Security = 1);


        //Task<T> GetAsyncA<T>(string NoUrl);
        //Task<T> GetAsync<T>(string NoUrl);
        //Task<T> PostAsyncA<T>(string NoUrl, object Model);
        //Task<T> PostAsync<T>(string NoUrl, object Model);
        MensajeModel GetMensaje();
    }
    public class HttpClientFactory2 : IHttpClientFactory2
    {
        public HttpClientFactory2(
            IHttpClientFactory clienteFactory)
        {
            _httpClientFactory = clienteFactory;
        }

        private IHttpClientFactory _httpClientFactory;
        private MensajeModel Mensaje { get; set; }


      public async Task<T> OneAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            if (Model == null)
                return (T) new object {};

            T Obj = await Async<T>(NoUrl, Model, Method.Get, Security);
            Obj = Obj.StateModel();
            Obj = Obj.AssignNotNullProperties(Model);
            return Obj;

            //Type t = Model.GetType();
            //PropertyInfo Property = t.GetProperty("CoEstadoPagina");
            //if (Property != null)
            //{
            //    object Value = Property.GetValue(Model, null);
            //    if (Value != null)
            //    {
            //        //if ( int.Parse(Value.ToString()) == EnuCommon.CoEstadoPagina.Edicion) { 
            //        if ( (int)Value == EnuCommon.CoEstadoPagina.Edicion) {
            //            T Obj = await Async<T>(NoUrl, Model, Method.Get, Security);
            //            Obj = Obj.StateModel();
            //            return Obj;
            //        }
            //    }               
            //}


            //return (T)new object { };
        }

        public async Task<T> ListAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            return await Async<T>(NoUrl, Model, Method.Get, Security);
        }

        public async Task<T> PostAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            T Obj = await Async<T>(NoUrl, Model, Method.Post, Security);
            Obj = Obj.StateModel();
            return Obj;
        }

        private async Task<T> Async<T>(string NoUrl, object Model, int method = 1, int security = 1)
        {
            string Api = "Api";
            if (security == Security.Anonymous)
            {
                Api = "ApiA";
            }

            if (method == Method.Get)
            {
                string QueryString = Model.GetQueryString2();
                return await _GetAsync<T>(NoUrl + "?" + QueryString, Api);
            }
            else 
            {
                return await _PostAsync<T>(NoUrl, Api, Model);
            }
        }     


        public MensajeModel GetMensaje() {
            return Mensaje;
        }

        private async Task<T> _GetAsync<T>(string NoUrl, string Api)
        {
            //Mensaje = null;
            using (HttpClient ApiA = _httpClientFactory.CreateClient(Api))
            {
                using (HttpResponseMessage res = await ApiA.GetAsync(NoUrl))
                {
                    if (res.StatusCode == HttpStatusCode.OK)
                    {
                        Stream Token = await res.Content.ReadAsStreamAsync();
                        return await Token.DeserializaStream<T>();
                    }
                    else
                    {
                        Stream StreamMensaje = await res.Content.ReadAsStreamAsync();
                        Mensaje = await StreamMensaje.DeserializaStream<MensajeModel>();
                        return default(T);
                        //return Mensaje;
                    }
                }
            }
        }

        private async Task<T> _PostAsync<T>(string NoUrl, string Api, object Model)
        {
            //Mensaje = null;            
            StringContent data = new StringContent(Model.Serializa(), Encoding.UTF8, "application/json");

            using (HttpClient ApiA = _httpClientFactory.CreateClient(Api))
            {
                using (HttpResponseMessage res = await ApiA.PostAsync(NoUrl, data))
                {
                    if (res.StatusCode == HttpStatusCode.OK || res.StatusCode == HttpStatusCode.Accepted || res.StatusCode == HttpStatusCode.Created)
                    {
                        Stream Token = await res.Content.ReadAsStreamAsync();
                        return await Token.DeserializaStream<T>();
                        //return r;
                    }
                    else
                    {
                        Stream StreamMensaje = await res.Content.ReadAsStreamAsync();
                        Mensaje = await StreamMensaje.DeserializaStream<MensajeModel>();
                        return default(T);
                    }
                }
            }
        }


    }
    public class BaseApiController : ControllerBase, IHttpClientFactory2
    {
        private HttpClientFactory2 _http = null;
        public BaseApiController(
             IHttpClientFactory clienteFactory)
        {
            _http = new HttpClientFactory2(clienteFactory);
            //_httpClientFactory = clienteFactory;
        }

        public async Task<T> OneAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            return await _http.OneAsync<T>(NoUrl, Model, Security);
        }

        public async Task<T> ListAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            return await _http.ListAsync<T>(NoUrl, Model, Security);
        }

        public async Task<T> PostAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            return await _http.PostAsync<T>(NoUrl, Model, Security);
        }
        public MensajeModel GetMensaje()
        {
            return _http.GetMensaje();
        }

        public void msgExito(string _msg) { AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Exito }); }
        public void msgInformacion(string _msg) { AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Informacion }); }
        public void msgPeligro(string _msg) { AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro }); }
        public void msgAdvertencia(string _msg) { AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia }); }

        public void AnadirMensaje(MensajeModel i)
        {
            List<MensajeModel> r = new List<MensajeModel>();
            byte[] Men;
            if (HttpContext.Session.TryGetValue(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE, out Men))
            {
                r = Men.ByteToListObject<MensajeModel>();
            }
            r.Add(i);
            HttpContext.Session.SesionSet(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE, r);
        }

        public bool ModeloValido
        {
            get
            {
                List<MensajeModel> r = HttpContext.Session.SesionGets<MensajeModel>(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE);
                if (r != null) { return true; }
                else
                {
                    HttpContext.Session.Remove(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE);
                    return false;
                }
            }
        }


        public List<MensajeModel> Mensajee()
        {
            return HttpContext.Session.SesionGetsAndRemove<MensajeModel>(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE);
        }

        //public static string MsgExito(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Exito }.Serializa();
        //}

        //public static string MsgInformacion(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Informacion }.Serializa();
        //}
        //public static string MsgAdvertencia(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia }.Serializa();
        //}

        //public static string MsgPeligro(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro }.Serializa();
        //}

      
        //}
    }
    public  partial class BaseController : Controller, IHttpClientFactory2
    {

        //public IHttpClientFactory _httpClientFactory;

        private HttpClientFactory2 _http = null;
        public BaseController(
             IHttpClientFactory clienteFactory)
        {
            _http = new HttpClientFactory2(clienteFactory);
            //_httpClientFactory = clienteFactory;
        }


        public async Task<T> OneAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            return await _http.OneAsync<T>(NoUrl, Model, Security);
        }

        public async Task<T> ListAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            return await _http.ListAsync<T>(NoUrl, Model,  Security);
        }

        public async Task<T> PostAsync<T>(string NoUrl, object Model, int Security = 1)
        {
            return await _http.PostAsync<T>(NoUrl, Model, Security);
        }


        //public async Task<T> Async<T>(string NoUrl, object Model, int method = 1, int security = 1)
        //{
        //    T Obj = await _http.Async<T>(NoUrl, Model, method, security);

        //    bool IsEnumerable =  Obj.GetType().GetInterfaces().Any(t => t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IEnumerable<>));

        //    //T Obj2 = (T)Activator.CreateInstance<T>();
        //    //bool IsEnumerable = typeof(IEnumerable).IsAssignableFrom(Obj2.GetType());

        //    if (!IsEnumerable)
        //    {
        //        Obj = Obj.StateModel();
        //    }



        //    return Obj;

        //}  
        public MensajeModel GetMensaje()
        {
            return _http.GetMensaje();
        }


        //private async Task<T> _GetAsync<T>(string NoUrl, string Api)
        //{
        //    using (HttpClient ApiA = _httpClientFactory.CreateClient(Api))
        //    {
        //        using (HttpResponseMessage res = await ApiA.GetAsync(NoUrl))
        //        {
        //            if (res.StatusCode == HttpStatusCode.OK)
        //            {
        //                Stream Token = await res.Content.ReadAsStreamAsync();
        //                return await Token.DeserializaStream<T>();
        //                //return r;
        //            }
        //            else
        //            {
        //                Stream StreamMensaje = await res.Content.ReadAsStreamAsync();
        //                Mensaje = await StreamMensaje.DeserializaStream<MensajeModel>();
        //                return default(T);
        //            }
        //        }
        //    }
        //}



        public void msgExito(string _msg) { Yo.AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Exito }); }
        public void msgInformacion(string _msg) { Yo.AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Informacion }); }
        public void msgPeligro(string _msg) { Yo.AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro }); }
        public void msgAdvertencia(string _msg) { Yo.AnadirMensaje(new MensajeModel() { NoMensaje = _msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia }); }



        public static string MsgExito(string msg = null)
        {
            return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Exito }.Serializa();
        }

        public static string MsgInformacion(string msg = null)
        {
            return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Informacion }.Serializa();
        }
        public static string MsgAdvertencia(string msg = null)
        {
            return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Advertencia }.Serializa();
        }

        public static string MsgPeligro(string msg = null)
        {
            return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = EnuCommon.CoTipoMensaje.Peligro }.Serializa();
        }

        public bool ModeloValido
        {
            get
            {
                List<MensajeModel> r = HttpContext.Session.SesionGets<MensajeModel>(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE);
                if (r != null) { return true; }
                else
                {
                    HttpContext.Session.Remove(EnuCommon.GLOBAL_NAME_SESSION_MESSAGE);
                    return false;
                }
            }
        }

        public async Task<CtlUpload> FileUpload(CtlUpload file)
        {
            //CtlUpload File = new CtlUpload()
            //{
            //    TxEndProcessFunction = "CargaLogoEmpresa",
            //    TipoArchivo = EnuTipoGeneral.FormatoArchivo.Maestro.LogoEmpresa,
            //    TxImageName = "ImgEmpresa",
            //    Id = c.CoEmpresa.Text(),
            //};

            TipoGeneralModel Tipo = await OneAsync<TipoGeneralModel>("Maestro/TipoGeneralApi/GetById", new TipoGeneralModel()
            {
                CoModulo = file.TipoArchivo.CoModulo,
                CoTipo = file.TipoArchivo.CoTipoFormato,
                CoGrupo = file.TipoArchivo.CoGrupo
            });

            if (Tipo != null)
            {
                file.TxAcceptedFormat = Tipo.NoTipo.Mayuscula();
            }

            if (file.TipoArchivo.FlPreview == 1)
            {
                file.FlMultiple = 0;
               
            }
            file.FlPreview = file.TipoArchivo.FlPreview;
            file.TxTitle = file.TipoArchivo.TxTitulo;

            file.CoSendTo = file.TipoArchivo.CoSendTo;
            return file;
        }


     




       
    }

    //public  class BaseViewComponent : ViewComponent, IHttpClientFactory2
    //{

    //    //public IHttpClientFactory _httpClientFactory;

    //    private HttpClientFactory2 _http = null;
    //    public BaseViewComponent(
    //         IHttpClientFactory clienteFactory)
    //    {
    //        _http = new HttpClientFactory2(clienteFactory);
    //        //_httpClientFactory = clienteFactory;
    //    }

    //    public async Task<T> Async<T>(string NoUrl, object Model, int method = 1, int security = 1)
    //    {
    //        return await _http.Async<T>(NoUrl, Model, method, security);
    //    }
    //    public MensajeModel GetMensaje()
    //    {
    //        return _http.GetMensaje();
    //    }

    //}



}

