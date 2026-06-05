using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Session;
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
    public class AuthenticationDelegatingHandler2 : DelegatingHandler
    {
       

     

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            GlobalTokenModel Token = Yo.GetToken();
            DateTime DateUtc = DateTime.UtcNow;
            DateTime FeUtcExpira = DateTime.ParseExact(Token.FeExpiration, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
            if (DateUtc > FeUtcExpira)
            {
                //Token = await Async<GlobalTokenModel>("AccountApi/RenewToken", Token, Method.Post, Security.Anonymous);
                Yo.SetToken(Token);
            }                       

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", Token.NoAccessToken);

            //            request.Headers.Authorization = new AuthenticationHeaderValue(Token.NoScheme, "Bearer " + Token.NoAccessToken);
            
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
            
            //if (response.StatusCode == HttpStatusCode.Unauthorized || response.StatusCode == HttpStatusCode.Forbidden)
            //{
                //GlobalTokenModel TokenModel = await Async<GlobalTokenModel>("AccountApi/RenewToken", Token, Method.Post, Security.Anonymous);
                //if (TokenModel != null)
                //{
                //    Yo.SetToken(TokenModel);
                //}                
                //request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", TokenModel.NoAccessToken);               
                //response = await base.SendAsync(request, cancellationToken);
            //}

            return response;
        }
    }

    public class AuthenticationAnonymousDelegatingHandler2 : DelegatingHandler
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
