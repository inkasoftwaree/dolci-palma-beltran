using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Filtro;
using Mozo.Helper;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Net.Http;
using System.Threading.Tasks;

namespace Mozo.Controllers.api
{
    [ApiController]
    [Produces("application/json")]
    [Route("[controller]")]
    public class AccountApiController : BaseApiController
    {
        public AccountApiController(
            IHttpClientFactory _httpClientFactory
         ) : base(_httpClientFactory)
        {}


        //[HttpPost()]
        //[Route("[action]")]
        //[AllowAnonymous]
        //public async Task<IActionResult> GetToken()
        //{
        //    GlobalTokenModel Token = Yo.GetToken();

        //    DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(0);// .FromUnixTimeSeconds(1000);
        //    long unixTimeStampInMilliseconds = dateTimeOffset.ToUnixTimeSeconds();

        //    //DateTime DateUtc = DateTime.UtcNow;
        //    //DateTime FeUtcExpira = DateTime.ParseExact(Token.FeUtcExpiration, "yyyyMMddHHmmss", System.Globalization.CultureInfo.InvariantCulture);
        //    if (unixTimeStampInMilliseconds > Token.FeUtcExpiration)
        //    {
        //        Token = await Async<GlobalTokenModel>("AccountApi/RenewToken", Token, Method.Post, Security.Anonymous);
        //        Yo.SetToken(Token);
        //    }
        //    return Ok(Token);
        //}

        [HttpPost()]
        [Route("[action]")]
        [AllowAnonymous]
        public async Task<IActionResult> GetToken()
        {
            GlobalTokenModel Token = Yo.GetToken();
            //long FeUtcNow = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            DateTime FeUtcExpiration = Token.FeUtcExpiration.FechaUtc().AddMinutes(EnuCommon.GLOBAL_TOTAL_MINUTE_EXTRA_TOKEN);
            DateTime FeUtcNow = DateTimeOffset.UtcNow.DateTime;

            //if (FeUtcNow < (Token.FeUtcExpiration + EnuCommon.GLOBAL_TOTAL_SEGUNDO_EXTRA_TOKEN))
            if (FeUtcNow > FeUtcExpiration)
            {
                Token = await PostAsync<GlobalTokenModel>("AccountApi/RenewToken", Token, Security.Anonymous);
                Yo.SetToken(Token);
            }
            return Ok(Token);            
        }
          


    }

  

}