using Mozo.Comun.Helper.Global;

using System;
using System.Collections.Generic;
using System.IO;

namespace Mozo.Comun.Helper.Enu
{
    public static class EnuCommon
    {

        //public static readonly int CO_PROCESO_POR_DEFECTO = 100;

        public static readonly int GLOBAL_ID_USER_EXTERNAL = -100;


        // public static  Func<int, string> GLOBAL_NAME_SESSION = (CoEmpresa) => System.AppDomain.CurrentDomain.FriendlyName + CoEmpresa.ToString();
        public static readonly string GLOBAL_NAME_SESSION_CREDENTIAL = AppDomain.CurrentDomain.FriendlyName + "Session";

        public static readonly string GLOBAL_NAME_SESSION_MENU = AppDomain.CurrentDomain.FriendlyName + "Menu";
        

        public static readonly string GLOBAL_NAME_SESSION_TOKEN = AppDomain.CurrentDomain.FriendlyName + "Token";

        public static readonly string GLOBAL_NAME_SESSION_MESSAGE = AppDomain.CurrentDomain.FriendlyName + "Mensaje";

        public static readonly string GLOBAL_NAME_SESSION_CAPCHA = AppDomain.CurrentDomain.FriendlyName + "Capcha";



        public static readonly long GLOBAL_TOTAL_MINUTE_EXTRA_TOKEN = -3;



        //"dd/MM/yyyy HH:mm:tt";
        //"dd/MM/yyyy hh:mm:ss tt" site.js
        public static readonly string formatoFecha = "dd/MM/yyyy HH:mm:ss";
        //public static readonly string formatoFechaBD = "dd/MM/yyyy";
        public static readonly string formatoFechaHTML5 = "yyyy-MM-dd";
        // EXITO = 1, INFORMACION = 2, ADVERTENCIA = 3, PELIGRO = 4

        public static readonly string menRegistroModificacion = "Se registró las modificaciones";

        public static readonly string menExito = "Se realizo los cambios correctamente";
        public static readonly string menInformacion = "Se esta procesando la información";
        public static readonly string menAdvertencia = "Tenga precaución al registrar";
        public static readonly string menPeligro = "Existe errores";


        //public static string msgExito(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Exito }.Serializa();
        //}

        //public static string msgInformacion(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Informacion }.Serializa();
        //}
        //public static string msgAdvertencia(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Advertencia }.Serializa();
        //}

        //public static string msgPeligro(string msg = null)
        //{
        //    return new MensajeModel() { NoMensaje = msg, CoTipoMensaje = CoTipoMensaje.Peligro }.Serializa();
        //}

        public static readonly string menMuestraRegistro = "Se visualiza el registro";
        public static readonly string menNoMuestraRegistro = "No se encontro el registro";
        public static readonly string menMuestranRegistros = "Se vizualizan los registros";
        public static readonly string menRegistroElimino = "Se eliminó el registro";

        public static readonly string menSeleccionHtmlSelect = "Seleccionar..";

        public static readonly string RutaVistaMensaje = "~/_Mensaje";//Ruta de la vista del mensaje al usuario


        private static readonly string _RutaCarpetaTemporal = "Temporal";
        //private static readonly string _RutaCarpetaDocumento = "/Documentos";

        public static string RutaCarpetaTemporal(bool FlWeb = false)
        {
            if (FlWeb == true)
            {
                return string.Concat("~/", _RutaCarpetaTemporal);
            }
            else
            {
                string NoRuta = Directory.GetCurrentDirectory();
                NoRuta = string.Concat(NoRuta, "\\", _RutaCarpetaTemporal, "\\");
                //NoRuta = NoRuta.Replace("\\", "/");
                return NoRuta;
            }
        }

        public static List<int> RandomListUnica = new List<int>();

        public static class CoTipoEntidad
        {
            public const int Tipo = 1;
            public const int Persona = 2;
            public const int FormatoArchivo = 3;
        }

        public static class Size
        {
            public const int Standart = 1;
            public const int Small = 2;
            public const int Icon = 3;
        }
        public static class Alineacion
        {
            public const int Derecho = 1;
            public const int Izquierdo = 2;
        }

        public static class FormatoFecha
        {
            public const int SoloFecha = 1;
            public const int SoloHora = 2;
            public const int FechaYHora = 3;
            public const int FechaNombre = 4;
            public const int FechaYHoraNombre = 5;
            public const int MesNombre = 6;
            public const int DiaNombre = 7;
        }

        public static class CoTipoBoton
        {

            public const int Nuevo = 1;
            public const int Graba = 2;
            public const int Elimina = 3;
            public const int Busca = 4;
            public const int Reporte = 5;
            public const int Salir = 6;
            public const int Refresca = 7;
            public const int Ejecuta = 8;
            public const int Edita = 9;
            public const int Adjunto = 10;

            public const int Mas = 11;
            public const int Menos = 12;

            public const int NuevoCabecera = 13; //Sin Icono

            public const int Traspaso = 14;

            public const int Seleccion = 15;
            public const int Check = 16;
            public const int Activo = 17;
            public const int Inactivo = 18;

            public const int Separator = 19;

            public const int LinkSelf = 20;
            public const int LinkBlank = 21;

            public const int Question = 22;


        }


        public static class CoEstadoPagina
        {
            public const int Ninguno = 0;
            public const int Nuevo = 1;
            public const int Edicion = 2;
            public const int Preliminar = 3;
            public const int Insertar = 4;
            public const int NuevoPrimeraVez = 5;
            public const int EdicionLote = 6;
            public const int Eliminado = 7;
        }

        public static class CoTipoMensaje
        {
            public const int Exito = 1;
            public const int Informacion = 2;
            public const int Advertencia = 3;
            public const int Peligro = 4;
        }


        // Agrupados por Area


        //Otros//

        public static class CoEnviarA
        {
            public const int CarpetaDocumento = 1;
            public const int CarpetaTemporal = 2;
            public const int BaseDatos = 3;
        }


    }




}

