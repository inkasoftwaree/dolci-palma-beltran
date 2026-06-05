using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Mozo.Helper;
using Mozo.Model;

namespace Mozo.Filtro
{
    public class AuthenticationDelegatingHandler : DelegatingHandler, IHttpClientFactory2
    {
        private HttpClientFactory2 _http = null;
        public AuthenticationDelegatingHandler(
            IHttpClientFactory clienteFactory)
        {
            _http = new HttpClientFactory2(clienteFactory);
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

        //private async Task<GlobalTokenModel> GetToken()
        //{
        //    var token = _accessTokensCacheManager.GetToken(_clientCredentials.ClientId);
        //    if (token == null)
        //    {
        //        token = await GetNewToken(_clientCredentials);
        //        _accessTokensCacheManager.AddOrUpdateToken(_clientCredentials.ClientId, token);
        //    }
        //    return token;
        //}

        

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {

            GlobalTokenModel Token = Yo.GetToken();

            DateTime FeUtcExpiration = Token.FeUtcExpiration.FechaUtc().AddMinutes(EnuCommon.GLOBAL_TOTAL_MINUTE_EXTRA_TOKEN);
            DateTime FeUtcNow = DateTimeOffset.UtcNow.DateTime;
            //long FeUtcNow = DateTimeOffset.UtcNow.ToUnixTimeSeconds();            
            if (FeUtcNow > FeUtcExpiration)
            {
                Token = await PostAsync<GlobalTokenModel>("AccountApi/RenewToken", Token, Security.Anonymous);
                Yo.SetToken(Token);
            } 
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token.NoAccessToken);
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);                     
            return response;
        }

    }

    public class AuthenticationAnonymousDelegatingHandler : DelegatingHandler
    {
      

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);          
            //if (response.StatusCode != HttpStatusCode.OK)
            //{
               
            //    //Stream StreamMensaje = await response.Content.ReadAsStreamAsync();
            //    //MensajeModel Mensaje = await StreamMensaje.DeserializaStream<MensajeModel>();
            //    //Yo.AnadirMensaje(Mensaje);
                
            //}
            return response;
        }
    }



}
