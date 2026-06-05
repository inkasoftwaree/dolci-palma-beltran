using Microsoft.AspNetCore.Http;
using Mozo.Comun.Data;
using Mozo.Comun.Helper;
using Mozo.Comun.IData;
using Mozo.DaSeguridad.Interface.UnitOfWork;
using System;
using System.Security.Claims;
using System.Security.Principal;

namespace Mozo.DaSeguridad.UnitOfWork
{
    public partial class UnitOfWork : BaseUnitOfWork, IUnitOfWork
    {
        //private readonly IHttpContextAccessor _accessor;
        public UnitOfWork(
            IDbContext context
            //, IHttpContextAccessor accessor
        ) : base(context, true, "Seguridad")
        {

        }

        public ClaimsPrincipal User { get; set; }
    }


}
