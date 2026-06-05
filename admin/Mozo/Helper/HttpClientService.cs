//using Mozo.Comun.Helper.Global;
//using Mozo.Model;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Net;
//using System.Net.Http;
//using System.Text;
//using System.Threading.Tasks;

//namespace Mozo.Helper
//{
//    public static class Method2
//    {
//        public static int Get { get { return 1; } }
//        public static int Post { get { return 2; } }
//    }
//    public static class Security2
//    {
//        public static int Token = 1;
//        public static int Anonymous = 2;
//    }

//    public interface IHttpClientFactory3
//    {
//        Task<T> Async<T>(string NoUrl, object Model, int Method = 1, int Security = 1);
//        //Task<T> GetAsyncA<T>(string NoUrl);
//        //Task<T> GetAsync<T>(string NoUrl);
//        //Task<T> PostAsyncA<T>(string NoUrl, object Model);
//        //Task<T> PostAsync<T>(string NoUrl, object Model);
//        MensajeModel GetMensaje();
//    }
//    public class HttpClientService : IHttpClientFactory3
//    {
//        public HttpClientService(IHttpClientFactory httpClient)
//        {
//            _httpClientFactory = httpClient;
//        }


//        private IHttpClientFactory _httpClientFactory;
//        private MensajeModel Mensaje { get; set; }

//        public async Task<T> Async<T>(string NoUrl, object Model, int method = 1, int security = 1)
//        {
//            string Api = "Api";
//            if (security == Security.Anonymous)
//            {
//                Api = "ApiA";
//            }

//            if (method == Method.Get)
//            {
//                string QueryString = Model.GetQueryString();
//                return await _GetAsync<T>(NoUrl + "?" + QueryString, Api);
//            }
//            else
//            {
//                return await _PostAsync<T>(NoUrl, Api, Model);
//            }
//        }


//        public MensajeModel GetMensaje()
//        {
//            return Mensaje;
//        }

//        private async Task<T> _GetAsync<T>(string NoUrl, string Api)
//        {
//            //Mensaje = null;
//            using (HttpClient ApiA = _httpClientFactory.CreateClient(Api))
//            {
//                using (HttpResponseMessage res = await ApiA.GetAsync(NoUrl))
//                {
//                    if (res.StatusCode == HttpStatusCode.OK)
//                    {
//                        Stream Token = await res.Content.ReadAsStreamAsync();
//                        return await Token.DeserializaStream<T>();
//                    }
//                    else
//                    {
//                        Stream StreamMensaje = await res.Content.ReadAsStreamAsync();
//                        Mensaje = await StreamMensaje.DeserializaStream<MensajeModel>();
//                        return default(T);
//                    }
//                }
//            }
//        }

//        private async Task<T> _PostAsync<T>(string NoUrl, string Api, object Model)
//        {
//            //Mensaje = null;            
//            StringContent data = new StringContent(Model.Serializa(), Encoding.UTF8, "application/json");

//            using (HttpClient ApiA = _httpClientFactory.CreateClient(Api))
//            {
//                using (HttpResponseMessage res = await ApiA.PostAsync(NoUrl, data))
//                {
//                    if (res.StatusCode == HttpStatusCode.OK || res.StatusCode == HttpStatusCode.Accepted || res.StatusCode == HttpStatusCode.Created)
//                    {
//                        Stream Token = await res.Content.ReadAsStreamAsync();
//                        return await Token.DeserializaStream<T>();
//                        //return r;
//                    }
//                    else
//                    {
//                        Stream StreamMensaje = await res.Content.ReadAsStreamAsync();
//                        Mensaje = await StreamMensaje.DeserializaStream<MensajeModel>();
//                        return default(T);
//                    }
//                }
//            }
//        }


//    }





//}
