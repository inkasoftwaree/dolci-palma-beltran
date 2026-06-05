using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Mozo.BlSeguridad.Model;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Enu;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


    public static class TokenUtilitario
    {       

        public static string GenerateTokenJwt(PermisoModel c)
        {
        // appsetting for Token JWT

        //IConfigurationSection d = configuration.GetSection("AppSettings");
        //c.UrlBaseWebApi = d.GetSection("UrlBaseWebApi").Value;

        string ClaveSecreta = null;// Glo.WebConfig.Jwt.Key();
            //string AudienciaToken = CO_Constante.GetWebApiAudienciaToken();
            //string EmisorToken = CO_Constante.GetWebApiEmisorToken();
            int NuDuracionMinuto = 10;//  Glo.WebConfig.Jwt.Duracion(); 

        SymmetricSecurityKey securityKey = new SymmetricSecurityKey(System.Text.Encoding.Default.GetBytes(ClaveSecreta));
            SigningCredentials signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Datos del usuario
            IList<Claim> claimCollection = null;

            claimCollection = new List<Claim>
                {
                    new Claim("CoUsuario", c.CoPersona.Text())
                    ,new Claim("CoEmpresa", c.CoEmpresa.Text())
                    ,new Claim("CoEmpresa", c.CoEmpresa.Text())
                    ,new Claim("NoUsuario", c.NoUsuario)
                    ,new Claim("NoEmpresa", c.NoEmpresa)
                    // ,new Claim("FeIngreso", DateTime.Now.ToString("yyyyMMdd"))
                };

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(claimCollection);

            // create token to the user
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();

            JwtSecurityToken jwtSecurityToken = tokenHandler.CreateJwtSecurityToken(
                    //audience: "http://localhost:49220",
                    //issuer: "http://localhost:49220",
                    subject: claimsIdentity,
                    issuedAt: DateTime.UtcNow,
                    notBefore: DateTime.UtcNow,
                    expires: DateTime.UtcNow.AddMinutes(NuDuracionMinuto),
                    signingCredentials: signingCredentials
            );

            string jwtTokenString = tokenHandler.WriteToken(jwtSecurityToken);
            //JwtSecurityToken secToken = new JwtSecurityToken(header, payload);
            return jwtTokenString;

        }


    }

