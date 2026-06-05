using System.ComponentModel;
namespace Mozo.Comun.Helper.Enu
{
    [Description("Seleccion de los tipos")]
    public class TipoSeleccionModel
    {
        [Description("Tipo entidad")]
        public int CoTipoEntidad;

        [Description("Grupo del tipo")]
        public int CoGrupo;

        [Description("Módulo del tipo")]
        public int CoModulo;

        [Description("Tipo de persona")]
        public int CoTipoPersona;

       

        [Description("Empresa")]
        public int CoEmpresa;

        [Description("Titulo del formulario")]
        public string TxTitulo;

        // Formato archivo
        [Description("Formato archivo")]
        public int CoTipoFormato;

        [Description("Con vista preliminar de la imagen")]
        public int FlPreview;

        [Description("Se graba directamente en la base de datos o una carpeta temporal")]
        public int CoSendTo;

        [Description("Funcion javaScript que indica que se selecciono el registro")]
        public int NoFuncion;

        //[Description("Funcion de java script cunando termina el proceso de load")]
        //public string TxEndProcessFunction;
    }

    //TxEndProcessFunction = "CargaLogoEmpresa",
    //                        TipoArchivo = EnuTipoGeneral.FormatoArchivo.Maestro.LogoEmpresa,
    //                        CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,
    //                        FlPreview = 1,
    //                        TxImageName = "ImgEmpresa",
    //                        Id= Model.CoEmpresa.Text(),
    //                        TxTitle = "Logo de la empresa",

    public static class EnuTipoGeneral
    {
        public const int TipoDocumento = 1;
        public const int Dia = 2;
        public const int Mes = 3;
        public const int Anio = 4;
        public const int EstadoCivil = 5;
       // public const int FormatoArchivoo = 6;
        public static class FormatoArchivo
        {
            public static class Condominio
            {
                public static TipoSeleccionModel MinutaPredio = new TipoSeleccionModel() {FlPreview =1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal,  CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 1, CoModulo =2, CoGrupo = 6, TxTitulo="Minuta del predio"  };
                public static TipoSeleccionModel ContratoAlquiler = new TipoSeleccionModel() { FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 2, CoModulo = 2, CoGrupo = 6, TxTitulo = "Contrato de alquiler" };
            }
            public static class Soporte
            {
                public static TipoSeleccionModel Sustento = new TipoSeleccionModel() { FlPreview = 0, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 3, CoModulo = 5, CoGrupo = 6, TxTitulo = "Sustento del soporte" };
            }

            public static class Maestro
            {
                public static TipoSeleccionModel LogoEmpresa = new TipoSeleccionModel() { FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 4, CoModulo = -2, CoGrupo = 6, TxTitulo = "Logo de la empresa" };
                public static TipoSeleccionModel FotoPersona = new TipoSeleccionModel() { FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 5, CoModulo = -2, CoGrupo = 6, TxTitulo = "Foto de la persona" };
            }

            public static class Empresa
            {
                public static TipoSeleccionModel BlogImagen = new TipoSeleccionModel() { FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 6, CoModulo = -3, CoGrupo = 6, TxTitulo = "Imagen del Blog" };
                public static TipoSeleccionModel ClienteImagen = new TipoSeleccionModel() { FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 9, CoModulo = -3, CoGrupo = 6, TxTitulo = "Cliente de la empresa" };
                public static TipoSeleccionModel ServicioImagen = new TipoSeleccionModel() { FlPreview = 1, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 10, CoModulo = -3, CoGrupo = 6, TxTitulo = "Servicio de la empresa" };

            }

            public static class Boga
            {
                public static TipoSeleccionModel DocumentoExpediente = new TipoSeleccionModel() { FlPreview = 0, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 7, CoModulo = 8, CoGrupo = 6, TxTitulo = "Documento del expediente" };
                public static TipoSeleccionModel NotifiacionDocumento = new TipoSeleccionModel() { FlPreview = 0, CoSendTo = EnuCommon.CoEnviarA.CarpetaTemporal, CoTipoEntidad = EnuCommon.CoTipoEntidad.FormatoArchivo, CoTipoFormato = 8, CoModulo = 8, CoGrupo = 6, TxTitulo = "Notificación del Documento" };

            }
        }


        public const int DiaSemana = 10;

        public const int TipoPersonaa = 11;
        public static class TipoPersona
        {
            public static class Seguridad
            {
                public static TipoSeleccionModel Sistema = new TipoSeleccionModel() {CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 3, TxTitulo = "Usuarios del Sistema" };
            }

            public static class Condominio
            {
                public static TipoSeleccionModel Inquilino = new TipoSeleccionModel() {CoModulo= EnuSeguridad.Modulo.Condominio.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 4, TxTitulo = "Inquilino" };
                public static TipoSeleccionModel Propietario = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.Condominio.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 5, TxTitulo = "Propietarios" };
            }
            public static class Gasto
            {
                public static TipoSeleccionModel Beneficiario = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.GastosPersonales.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 7, TxTitulo = "Beneficiario" };
                public static TipoSeleccionModel Proveedor = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.GastosPersonales.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 8, TxTitulo = "Proveedor" };
            }
            public static class Soporte
            {
                public static TipoSeleccionModel Cliente = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.Soporte.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 6, TxTitulo = "Cliente" };
            }

            public static class Boga
            {
                public static TipoSeleccionModel Abogado = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.Boga.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 9, TxTitulo = "Abogado" };
                public static TipoSeleccionModel Notificado = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.Boga.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 12, TxTitulo = "Notificado" };
                public static TipoSeleccionModel Parte = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.Boga.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 13, TxTitulo = "Parte" };
            }

            public static class Empresa
            {
                public static TipoSeleccionModel Bloguero = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 10, TxTitulo = "Bloguero" };
                public static TipoSeleccionModel Cliente = new TipoSeleccionModel() { CoModulo = EnuSeguridad.Modulo.Empresa.CoModulo, CoTipoEntidad = EnuCommon.CoTipoEntidad.Persona, CoTipoPersona = 11, TxTitulo = "Cliente" };
            }
        }

        public static class Seguridad
        {
            public const int TipoPagina = 7;
        }
        public static class Condominio
        {
            public const int CalculoServicio = 8;

            public static class CoCalculoServicio
            {
                public const int Calculo1 = 1;
                public const int Calculo2 = 2;
                public const int Calculo3 = 3;
                public const int Calculo4 = 4;
                public const int Calculo5 = 5;
                public const int Calculo6 = 6;
                public const int Calculo7 = 7;
                public const int Calculo8 = 8;
                public const int Calculo9 = 9;
            }


            public const int TipoPredio = 9;


            public static class CoTipoPredio
            {
                public const int Condominio = 1;
                public const int Edificio = 2;
                public const int Apartamento = 3;
                public const int Cochera = 4;
            }

        }

    }

    public static class EnuTipo
    {
        public static class Maestro
        {
            public static TipoSeleccionModel Seccion = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 1, CoModulo = -2 };
            public static TipoSeleccionModel Rubro = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 2, CoModulo = -2 };
            public static TipoSeleccionModel Contrato = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 3, CoModulo = -2 };
            public static TipoSeleccionModel Cargo = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 4, CoModulo = -2 };
            public static TipoSeleccionModel Telefono = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 5, CoModulo = -2 };
            public static TipoSeleccionModel Profesion = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 6, CoModulo = -2 };
            public static TipoSeleccionModel Area = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 7, CoModulo = -2 };
            public static TipoSeleccionModel NivelEstudio = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 8, CoModulo = -2 };
        }

        public static class Condominio
        {
            public static TipoSeleccionModel Servicio = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 9, CoModulo = 2 };
            public static TipoSeleccionModel CuentaContable = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 10, CoModulo = 2 };
            public static TipoSeleccionModel Banco = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 17, CoModulo = 2 };
            public static TipoSeleccionModel ModoPago = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 18, CoModulo = 2 };

            //public const int Servicio = 9;
            //public const int CuentaContable = 10;
            //public const int Banco = 17;
            //public const int ModoPago = 18;

        }

        //        Categoria	14	3
        //Sub Categoria	15	3
        //Cuenta	16	3

        public static class Gasto
        {
            public static TipoSeleccionModel Categoria = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 14, CoModulo = 3 };
            public static TipoSeleccionModel SubCategoria = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 15, CoModulo = 3 };
            public static TipoSeleccionModel Cuenta = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 16, CoModulo = 3 };
            //public const int Categoria = 14;
            //public const int SubCategoria = 15;
            //public const int Cuenta = 16;
        }

        //        Formato material	19	4
        //Idioma	20	4
        //Forma adquisición	21	4
        //Perioricidad	22	4
        //Documento	23	4
        //Sección Periodico	24	4

        public static class Biblioteca
        {
            public static TipoSeleccionModel FormatoMaterial = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 19, CoModulo = 4 };
            public static TipoSeleccionModel Idioma = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 20, CoModulo = 4 };
            public static TipoSeleccionModel FormaAdquisicion = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 21, CoModulo = 4 };
            public static TipoSeleccionModel Periodicidad = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 22, CoModulo = 4 };
            public static TipoSeleccionModel Documento = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 23, CoModulo = 4 };
            public static TipoSeleccionModel SeccionPeriodico = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 24, CoModulo = 4 };

            //public const int FormatoMaterial = 19;
            //public const int Idioma = 20;
            //public const int FormaAdquisicion = 21;
            //public const int Periodicidad = 22;
            //public const int Documento = 23;
            //public const int SeccionPeriodico = 24;
        }
        //        Soporte	11	5
        //Sub soporte	12	5
        //Grupo	13	5
        public static class Soporte
        {
            public static TipoSeleccionModel Categoria = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 11, CoModulo = 5 };
            public static TipoSeleccionModel SubCategoria = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 12, CoModulo = 5 };
            public static TipoSeleccionModel Grupo = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 13, CoModulo = 5 };

            //public const int Categoria = 11;
            //public const int SubCategoria = 12;
            //public const int Grupo = 13;
        }
        //        Etiqueta	25	-3
        //Servicios	26	-3
        //Área prácticas	27	-3
        //Sub Servicios	31	-3
        public static class Empresa
        {
            public static TipoSeleccionModel BandejaEtiqueta = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 25, CoModulo = -3 };
            public static TipoSeleccionModel Servicio = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 26, CoModulo = -3 };
            public static TipoSeleccionModel AreaPractica = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 27, CoModulo = -3 };
            public static TipoSeleccionModel SubServicio = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 31, CoModulo = -3 };

            //public const int BandejaEtiqueta = 25;
            //public const int Servicio = 26;
            //public const int AreaPractica = 27;
            //public const int SubServicio = 31;
        }


        public static class Boga
        {
            public static TipoSeleccionModel MateriaExpediente = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 28, CoModulo = 8 };
            public static TipoSeleccionModel TipoDocumento = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 29, CoModulo = 8 };
            public static TipoSeleccionModel EstadoExpediente = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 30, CoModulo = 8 };
            public static TipoSeleccionModel SubMateriaExpediente = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 32, CoModulo = 8 };
            public static TipoSeleccionModel ParteExpediente = new TipoSeleccionModel() { CoTipoEntidad = EnuCommon.CoTipoEntidad.Tipo, CoGrupo = 33, CoModulo = 8 };
            //public const int MateriaExpediente = 28;
            //public const int TipoDocumento = 29;
            //public const int EstadoExpediente = 30;
        }

    }



}

