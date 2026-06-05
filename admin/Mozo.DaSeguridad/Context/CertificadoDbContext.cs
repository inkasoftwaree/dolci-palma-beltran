using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Mozo.Comun.Data;

namespace Mozo.DaSeguridad.Context
{
    public partial class CertificadoDbContext : DbContext, IDbContext
    {
        private readonly string _connstr;
        //private readonly string _pepe;

        public CertificadoDbContext(string connstr)
        {
            this._connstr = connstr;
            //this._pepe = pepe;
        }

        //public CertificadoDbContext(string connstr)
        //{
        //    this._connstr = connstr;
        //}

        public CertificadoDbContext(DbContextOptions<CertificadoDbContext> options)
            : base(options)
        {
           
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!string.IsNullOrWhiteSpace(this._connstr))
            {
                optionsBuilder.UseSqlServer(this._connstr, b => b.UseRowNumberForPaging());
               // optionsBuilder.UseSqlServer("wwwww");


            }
        }
    }
}
