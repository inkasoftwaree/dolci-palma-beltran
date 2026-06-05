namespace Mozo.Comun.Helper.Enu
{
    public static class EnuSeguridad
    {
        public static class CoTabPermiso
        {
            public const int Persona = 1;
            public const int Permiso = 2;
        }

        public static class TipoPagina
        {         
            public const int Pagina = 1;
            public const int SubPagina = 2;
            public const int VistaFlotante = 3;
            public const int ServicioWeb = 4;
        }
        public static class Modulo
        {
            public static class Empresa
            {
                public const int CoModulo = -3;
                public static class Perfil
                {
                    public const int Registrador = -11;
                }
            }

            public static class MaestroAdministrador
            {
                public const int CoModulo = -2;
                public static class Perfil
                {
                    public const int Administrador = -2;
                }
            }
            public static class SeguridadAdministrador
            {
                public const int CoModulo = -1;
                public static class Perfil
                {
                    public const int Administrador = -1;
                }
            }

            public static class MaestroUsuario
            {
                public const int CoModulo = 1;
                public static class Perfil
                {
                    public const int Registrador = 9;
                }
            }


            public static class Condominio
            {
                public const int CoModulo = 2;
                public static class Perfil
                {
                    public const int Registrador = 3;
                    public const int Consulta = 4;
                }
            }

            public static class GastosPersonales
            {
                public const int CoModulo = 3;
                public static class Perfil
                {
                    public const int Registrador = 8;
                }
            }
            public static class Biblioteca
            {
                public const int CoModulo = 4;
                public static class Perfil
                {
                    public const int Registrador = -9999999;
                }
            }
            public static class Soporte
            {
                public const int CoModulo = 5;
                public static class Perfil
                {
                    public const int Registrador = 5;
                    public const int Consulta = 6;
                }
            }
            public static class SeguridadUsuario
            {
                public const int CoModulo = 6;
                public static class Perfil
                {
                    public const int Registrador = 13;
                }
            }
            public static class Contabilidad
            {
                public const int CoModulo = 7;
                public static class Perfil
                {
                    public const int Registrador = -999999;
                }
            }
            public static class Boga
            {
                public const int CoModulo = 8;
                public static class Perfil
                {
                    public const int Registrador = 10;
                    public const int Cliente = 12;
                    
                }
            }
       


        }

    }



}

