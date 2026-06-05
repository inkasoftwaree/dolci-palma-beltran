using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.Tokens;
using Mozo.AppLogin.Interface.Service;
using Mozo.AppLogin.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Net;

namespace Mozo.Api.Filter
{

    public class Authentication : JwtBearerEvents
    {
        public IPaginaService _paginaService;
        public IModuloUsuarioService _moduloUsuarioService;
        public Authentication(
            IPaginaService paginaService
            , IModuloUsuarioService moduloUsuarioService
            )
        {
            _moduloUsuarioService = moduloUsuarioService;
            _paginaService = paginaService;
        }


        private bool GetPermiso(GlobalSessionModel c, string NoControlador, string NoAccion)
        {
            return true;
            List<ModuloUsuarioModel> ModuloUsuarioCol = _moduloUsuarioService.GetAllPersona(new ModuloUsuarioModel() { CoEmpresa = c.CoEmpresa, CoPersona = c.CoPersona }).ToList();
            foreach (ModuloUsuarioModel ModuloUsuario in ModuloUsuarioCol)
            {
                List<ServicioWebModel> ServicioWebCol = _paginaService.GetAllServicioWeb(new ServicioWebModel() { CoEmpresa = ModuloUsuario.CoEmpresa, CoModulo = ModuloUsuario.CoModulo, CoPersona = ModuloUsuario.CoPersona }).ToList();
                ServicioWebModel TmpServicioWeb = ServicioWebCol.Find(x => x.NoControlador.Minuscula() == NoControlador && x.NoAccion.Minuscula() == NoAccion);
                if (TmpServicioWeb != null)
                {
                    return true;
                }
            }
            return false;
        }



        public override Task TokenValidated(TokenValidatedContext context)
        {
            StringValues HeaderValues;
            //List<string> AudienciaCol = Glo.WebConfig.Jwt.Audience().Split(",").ToList();
            //if (context.Request.Headers.TryGetValue("origin", out HeaderValues))
            //{
            //    if (!AudienciaCol.Contains(HeaderValues.First()))
            //    {                   
            //        context.Fail("Origen no valido.");
            //        context.HttpContext.Response.StatusCode = 401;                   
            //        return Task.CompletedTask;
            //    }
            //}

            if (!UtilityJwt.TokenNoExpiro(context.SecurityToken.ValidTo, context.SecurityToken.ValidFrom))
            {
                //throw new SecurityTokenExpiredException("Token Expiro.");// SecurityTokenValidationException()
                context.Fail("Token Expiro.");
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Task.CompletedTask;
                //context.Fail("Token Expiro.");
                //context.HttpContext.Response.StatusCode = 401;
                //return Task.CompletedTask;
            }

            //ClaimsPrincipal identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
            ClaimsPrincipal Identidad = context.Principal;
            GlobalSessionModel GlobalSession = new GlobalSessionModel();
            //GlobalSession.CoEmpresa = Identidad.Claims.First(x => x.Type == "CoEmpresa").Value.Num();
            //GlobalSession.CoPermiso = Identidad.Claims.First(x => x.Type == "CoPermiso").Value.Num();
            //GlobalSession.CoUsuario = Identidad.Claims.First(x => x.Type == "CoUsuario").Value.Num();
            //GlobalSession.NoUsuario = Identidad.Claims.First(x => x.Type == "NoUsuario").Value;
            //GlobalSession.FeIngreso = Identidad.Claims.First(claim => claim.Type == "iat").Value;
            


            //**Verficar si tiene Captcha**//
            if (GlobalSession.NoCaptchaSistema.NoNulo())
            {
                if (context.Request.Headers.TryGetValue("NoCaptcha", out HeaderValues))
                {
                    if (GlobalSession.NoCaptchaSistema != HeaderValues.First().Text())
                    {
                        context.Fail("Codigo de la imagen incorrecto.");
                        context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                        return Task.CompletedTask;
                        //throw new SecurityTokenException("Codigo de la imagen incorrecto.");// SecurityTokenValidationException()
                        //context.Fail("Codigo de la imagen incorrecto");
                        //context.HttpContext.Response.StatusCode = 401;
                        //return Task.CompletedTask;
                    }
                }
                else
                {
                    context.Fail("Codigo de la imagen no ingresado.");
                    context.HttpContext.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return Task.CompletedTask;
                    //throw new SecurityTokenException("Codigo de la imagen no ingresado.");
                    //context.Fail("Codigo de la imagen no ingresado.");
                    //context.HttpContext.Response.StatusCode = 401;
                    //return Task.CompletedTask;
                }
            }
            //**Fin Verficar si tiene Captcha**//

            RouteValueDictionary rv = context.Request.RouteValues;
            object NoArea, NoControlador, NoAccion;
            rv.TryGetValue("area", out NoArea);
            rv.TryGetValue("controller", out NoControlador);
            rv.TryGetValue("action", out NoAccion);


            if (GetPermiso(GlobalSession, NoControlador.Minuscula(), NoAccion.Minuscula()) == false)
            {
                context.Fail("El usuario no tiene permiso a esta opción.");
                context.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                return Task.CompletedTask;
                //throw new SecurityTokenException("El usuario no tiene permiso a esta opción");
            }




            //context.HttpContext.Session.SesionSet(EnuCommon.GLOBAL_NAME_SESSION_CREDENTIAL, Usuario);
            //Glo.CacheSet("Usuario", StrUsuario);


            //context.HttpContext.Items.Add("Usuario", GlobalSession);
            return Task.CompletedTask;
        }

        public override Task Challenge(JwtBearerChallengeContext context)
        {


            //context.Error = "pepe";
            //context.ErrorDescription = context.AuthenticateFailure.Message;
            //context.ErrorUri = "pepeSDADADADuRIIIIII";
            return Task.CompletedTask;
        }


        //public virtual Task AuthenticationFailed(AuthenticationFailedContext context);        
        public override Task Forbidden(ForbiddenContext context)
        {
            return Task.CompletedTask;
        }
        public override Task MessageReceived(MessageReceivedContext context)
        {

            return Task.CompletedTask;
        }
        //public override Task TokenValidated(TokenValidatedContext context);

        public override Task AuthenticationFailed(AuthenticationFailedContext context)
        {

            return Task.CompletedTask;
        }

    }

    //public class JwtModel
    //{
    //    public string Key { get; set; }
    //    public string Audience { get; set; }
    //    public int Duracion { get; set; }

    //}
    public static class UtilityJwt
    {
        private static IList<Claim> GetClaim(PermisoModel c)
        {
          return new List<Claim>
                {
                    new Claim("CoEmpresa" , c.CoEmpresa.Text()),
                    new Claim("CoPermiso" , c.CoPermiso.Text()),
                    new Claim("CoPersona" , c.CoPersona.Text()),
                    new Claim("NoUsuario" , c.NoUsuario.Text()),
                    new Claim("CoIngreso" , c.CoIngreso.Text())
                };
        }

        public static GlobalTokenModel GenerateToken(PermisoModel c)
        {

            //Authorization
            byte[] SecretKey = Encoding.ASCII.GetBytes(Accessor.Configuration.GetSection("JwtBearerTokenSettings").GetSection("SecretKey").Value);
            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(SecretKey);
            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(GetClaim(c));
            // create token to the user
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            double NuDuration = double.Parse(Accessor.Configuration.GetSection("JwtBearerTokenSettings").GetSection("ExpiryTimeInMinute").Value);
            JwtSecurityToken jwtSecurityToken = tokenHandler.CreateJwtSecurityToken(
                    //audience: "http://localhost",
                    //issuer: "http://localhost",
                    subject: claimsIdentity,
                    issuedAt: DateTime.UtcNow,
                    notBefore: DateTime.UtcNow,
                    expires: DateTime.UtcNow.AddMinutes(NuDuration),
                    signingCredentials: signingCredentials
            );

            GlobalTokenModel TokenModel = new GlobalTokenModel();
            Guid guid = Guid.NewGuid();
            
            
            TokenModel.NoRefreshToken = guid.ToString().Replace("-", "");
            TokenModel.FeUtcExpiration = long.Parse(jwtSecurityToken.Claims.First(claim => claim.Type == "exp").Value);//Fecha de expedición
            TokenModel.FeUtcIssued = long.Parse(jwtSecurityToken.Claims.First(claim => claim.Type == "iat").Value);//Fecha de emisión


            TokenModel.NoAccessToken = tokenHandler.WriteToken(jwtSecurityToken);
            
            //JwtSecurityToken secToken = new JwtSecurityToken(header, payload);
            //var jwtToken = new JwtSecurityToken(token);

            
            //string FeIngreso = jwtSecurityToken.Claims.First(claim => claim.Type == "iat").Value;


            return TokenModel;

        }

        public static bool TokenNoExpiro(DateTime? To, DateTime? From)
        {
            //DateTime DateUtc = DateTime.UtcNow.AddMinutes(3);
            DateTime DateUtcNow = DateTime.UtcNow;
            bool valid = false;
            if ((To.HasValue && DateUtcNow < To) && (From.HasValue && DateUtcNow > From))
            {
                valid = true;
            }

            //var hasExpired = To < DateTime.UtcNow;
            return valid;
        }
        //Configuration.GetValue<JwtModel>("Jwt").Key
        public static TokenValidationParameters TokenParametro()
        {
            byte[] SecretKey = Encoding.ASCII.GetBytes(Accessor.Configuration.GetSection("JwtBearerTokenSettings").GetSection("SecretKey").Value);

            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(SecretKey);
            TokenValidationParameters validationParameters = new TokenValidationParameters()
            {
                ValidateAudience = false,
                ValidateIssuer = false,
                ValidateLifetime = false,
                ValidateActor = false,
                ValidateTokenReplay = false,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = securityKey,
                ClockSkew = TimeSpan.Zero
            };
            return validationParameters;
        }




        public static PermisoModel GetUsuario(GlobalTokenModel Token)
        {
            if (Token.NoAccessToken == null) { return null; }


            SecurityToken securityToken;
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            TokenValidationParameters validationParameters = TokenParametro();

            ClaimsPrincipal Identidad = tokenHandler.ValidateToken(Token.NoAccessToken, validationParameters, out securityToken);

            JwtSecurityToken jwtSecurityToken = securityToken as JwtSecurityToken;
            if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256))
            {
                throw new SecurityTokenException("Token invalido.");
                //return StatusCode(400, new BeMensaje() { TxMensaje = "Token invalido", IdTipoMensaje = Enu.IdTipoMensaje.Advertencia });
                //return null;
            }

            PermisoModel Permiso = new PermisoModel();
            Permiso.CoEmpresa = Identidad.Claims.First(x => x.Type == "CoEmpresa").Value.Num();
            Permiso.CoPermiso = Identidad.Claims.First(x => x.Type == "CoPermiso").Value.Num();
            Permiso.CoPersona = Identidad.Claims.First(x => x.Type == "CoPersona").Value.Num();
            Permiso.NoUsuario = Identidad.Claims.First(x => x.Type == "NoUsuario").Value;
            Permiso.CoIngreso = Identidad.Claims.First(x => x.Type == "CoIngreso").Value.Num();

            return Permiso;
        }


    


    }


}
