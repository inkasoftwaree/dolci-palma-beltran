namespace Mozo.Entity.Maestro
{
    public class EmpresaEntity : BaseEntity
    {

      
        public string NoCorreoClave { get; set; }
        
        public string NoVision { get; set; }
        public string NoMision { get; set; }
        public string TxQuienSoy { get; set; }
      
        public string NoTelefono { get; set; }
        public string NoCelular { get; set; }
        public string NoUrl { get; set; }
        public string NoUrlFacebook { get; set; }
        public string NoUrlTwitter { get; set; }
        public string NoUrlYoutube { get; set; }
        public string NoUrlLinkedLn { get; set; }
        public ArchivoEntity Archivo { get; set; }

       public string CoDepartamento { get; set; }
        public string CoProvincia { get; set; }
         public string CoDistrito { get; set; }
        public string CoUbigeo { get; set; }
        public string NoDepartamento { get; set; }
         public string NoProvincia { get; set; }
         public string NoDistrito { get; set; }
         public string NoDireccion { get; set; }
         public string NoEmpresa { get; set; }
        public string NoCorreo { get; set; }

        //otros des pues ver y borrar
        public int? FlModuloSeguridad { get; set; }
        public int? FlModuloMaestros { get; set; }
        public int? FlModuloCondominio { get; set; }
        public int? FlModuloGastoPersonales { get; set; }
        public int? FlModuloSoporte { get; set; }
        public int? FlModuloGastoPersonalesPerfilRegistrador
        {
            get
            {
                return 8;
            }
        }
        public int? FlModuloCondominioPerfilRegistrador
        {
            get
            {
                return 3;
            }
        }
        public int? FlModuloSoportePerfilRegistrador
        {
            get
            {
                return 5;
            }
        }

    }
}