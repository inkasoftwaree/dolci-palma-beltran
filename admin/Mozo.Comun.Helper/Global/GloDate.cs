using Mozo.Comun.Helper.Enu;
using System;
using System.Globalization;
namespace Mozo.Comun.Helper.Global
{
    public static partial class Glo
    {
        public static string[] MesCol = {
                    "Enero",
                    "Febrero",
                    "Marzo",
                    "Abril",
                    "Mayo",
                    "Junio",
                    "Julio",
                    "Agosto",
                    "Septiembre",
                    "Octubre",
                    "Noviembre",
                    "Diciembre"
                };


        private static void AsignarHoraSegunMeridiano(string Hh, string Meridiano)
        {

            if (Hh.Equals("12") == true) Meridiano = "pm";
            if (Hh.Equals("13") == true) { Hh = "01"; Meridiano = "pm"; }
            if (Hh.Equals("14") == true) { Hh = "02"; Meridiano = "pm"; }
            if (Hh.Equals("15") == true) { Hh = "03"; Meridiano = "pm"; }
            if (Hh.Equals("16") == true) { Hh = "04"; Meridiano = "pm"; }
            if (Hh.Equals("17") == true) { Hh = "05"; Meridiano = "pm"; }
            if (Hh.Equals("18") == true) { Hh = "06"; Meridiano = "pm"; }
            if (Hh.Equals("19") == true) { Hh = "07"; Meridiano = "pm"; }
            if (Hh.Equals("20") == true) { Hh = "08"; Meridiano = "pm"; }
            if (Hh.Equals("21") == true) { Hh = "09"; Meridiano = "pm"; }
            if (Hh.Equals("22") == true) { Hh = "10"; Meridiano = "pm"; }
            if (Hh.Equals("23") == true) { Hh = "11"; Meridiano = "pm"; }
            if (Hh.Equals("00") == true) { Hh = "12"; }

        }
        //yyyy
        //MM
        //dd
        public static string FechaBd(this object XobjValue, string NoHora = null)
        {
            if (XobjValue.EsNulo()) { return null; }
            string NoFecha = XobjValue.Text();
            if (NoFecha.Length == 10)
            {
                NoFecha = XobjValue.Text().Replace("-", "");
            }
            else if (NoFecha.Length == 8) {
                NoFecha = XobjValue.Text().Replace("-", "");
            }
            else
            {
                return null;
            }

            string NoHoraTmp = NoHora;
            if (NoHoraTmp.NoNulo())
            {
                NoHoraTmp = NoHoraTmp.HoraBd();
            }
            else
            {
                NoHoraTmp = null;
            }
            return string.Concat(NoFecha, NoHoraTmp);
        }
        private static string HoraBd(this object XobjValue)
        {
            if (XobjValue.EsNulo()) { return null; }
            if (XobjValue.Text().Length == 5)
            {
                return XobjValue.Text().Replace(":", "") + "00";
            }
            else { return null; }
        }

        public static DateTime FechaUtc(this long? unixTimeStamp)
        {
            // Unix timestamp is seconds past epoch
            DateTime dtDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds(unixTimeStamp ?? default);
            return dtDateTime;
        }

        public static string[] InputFecha(this object XobjValue)
        {
            // '2006-12-30' yyyy-MM-dd
            string Yyyy, Mm, Dd, Hh, Mi, Ss;
            string[] OutPut = { null, null };
            if (XobjValue.EsNulo()) { return OutPut; }
            if (XobjValue.Text().Length == 14)
            {
                Yyyy = XobjValue.ToString().Substring(0, 4);
                Mm = XobjValue.ToString().Substring(4, 2);
                Dd = XobjValue.ToString().Substring(6, 2);

                Hh = XobjValue.ToString().Substring(8, 2);
                Mi = XobjValue.ToString().Substring(10, 2);
                Ss = XobjValue.ToString().Substring(12, 2);

                OutPut[0] = string.Concat(Yyyy, "-", Mm, "-", Dd);
                OutPut[1] = string.Concat(Hh, ":", Mi);
            }
            if (XobjValue.Text().Length == 8)
            {
                Yyyy = XobjValue.ToString().Substring(0, 4);
                Mm = XobjValue.ToString().Substring(4, 2);
                Dd = XobjValue.ToString().Substring(6, 2);

                OutPut[0] = string.Concat(Yyyy, "-", Mm, "-", Dd);
                //OutPut[1] = string.Concat(Hh, ":", Mi);
            }
            else { return OutPut; }

            return OutPut;
        }





        //public const int SoloFecha = 1;
        //public class Dia
        //{
        //    public const int Numero = 1;
        //    public const int Nombre = 2;
        //}
        //public class Mes
        //{
        //    public const int Numero = 1;
        //    public const int Nombre = 2;
        //}


        public static string FechaHora(this string XobjValue, int CoFormatoFecha = EnuCommon.FormatoFecha.SoloFecha)
        {
            if (XobjValue.EsNulo()) { return null; }

            string Yyyy = null, Mm = null, Dd = null, Hh = null, Mi = null, Ss = null, MmNombre = null, DdNombre = null, Meridiano = "am";

            if (CoFormatoFecha == EnuCommon.FormatoFecha.SoloFecha)
            {
                if (XobjValue.ToString().Trim().Length >= 8)
                {
                    Yyyy = XobjValue.ToString().Substring(0, 4);
                    Mm = XobjValue.ToString().Substring(4, 2);
                    Dd = XobjValue.ToString().Substring(6, 2);

                    return string.Concat(Dd, "/", Mm, "/", Yyyy);
                }
                else
                {
                    return null;
                }
            }
            else if (CoFormatoFecha == EnuCommon.FormatoFecha.SoloHora)
            {
                Hh = XobjValue.ToString().Substring(8, 2);
                Mi = XobjValue.ToString().Substring(10, 2);
                Ss = XobjValue.ToString().Substring(12, 2);

                AsignarHoraSegunMeridiano(Hh, Meridiano);

                return string.Concat(Hh, ":", Mi, " ", Meridiano);

            }
            else if (CoFormatoFecha == EnuCommon.FormatoFecha.FechaYHora)
            {
                Yyyy = XobjValue.ToString().Substring(0, 4);
                Mm = XobjValue.ToString().Substring(4, 2);
                Dd = XobjValue.ToString().Substring(6, 2);

                Hh = XobjValue.ToString().Substring(8, 2);
                Mi = XobjValue.ToString().Substring(10, 2);
                Ss = XobjValue.ToString().Substring(12, 2);

                AsignarHoraSegunMeridiano(Hh, Meridiano);

                return string.Concat(Dd, "/", Mm, "/", Yyyy, " ", Hh, ":", Mi, " ", Meridiano);
            }
            else if (CoFormatoFecha == EnuCommon.FormatoFecha.FechaNombre)
            {
                Yyyy = XobjValue.ToString().Substring(0, 4);
                Mm = XobjValue.ToString().Substring(4, 2);
                Dd = XobjValue.ToString().Substring(6, 2);

                DateTime DateValue = new DateTime(Yyyy.Num(), Mm.Num(), Dd.Num());
                DdNombre = DateValue.ToString("dddd", new CultureInfo("es-ES"));
                //DdNombre = DdNombre.PriLetraMayuscula();
                MmNombre = MesCol[Mm.Num() - 1];

                return string.Concat(DdNombre, " ", Dd, " de ", MmNombre, " del ", Yyyy);

            }
            else if (CoFormatoFecha == EnuCommon.FormatoFecha.FechaYHoraNombre)
            {
                Yyyy = XobjValue.ToString().Substring(0, 4);
                Mm = XobjValue.ToString().Substring(4, 2);
                Dd = XobjValue.ToString().Substring(6, 2);

                Hh = XobjValue.ToString().Substring(8, 2);
                Mi = XobjValue.ToString().Substring(10, 2);
                Ss = XobjValue.ToString().Substring(12, 2);

                AsignarHoraSegunMeridiano(Hh, Meridiano);

                DateTime DateValue = new DateTime(Yyyy.Num(), Mm.Num(), Dd.Num());
                DdNombre = DateValue.ToString("dddd", new CultureInfo("es-ES"));
                //DdNombre = DdNombre.PriLetraMayuscula();
                MmNombre = MesCol[Mm.Num() - 1];

                return string.Concat(DdNombre, " ", Dd, " de ", MmNombre, " del ", Yyyy, " ", Hh, ":", Mi, " ", Meridiano);

            }
            else if (CoFormatoFecha == EnuCommon.FormatoFecha.MesNombre)
            {
                Mm = XobjValue.ToString().Substring(4, 2);
                MmNombre = MesCol[Mm.Num() - 1];
                return MmNombre;

            }
            else if (CoFormatoFecha == EnuCommon.FormatoFecha.DiaNombre)
            {
                Yyyy = XobjValue.ToString().Substring(0, 4);
                Mm = XobjValue.ToString().Substring(4, 2);
                Dd = XobjValue.ToString().Substring(6, 2);

                DateTime DateValue = new DateTime(Yyyy.Num(), Mm.Num(), Dd.Num());
                DdNombre = DateValue.ToString("dddd", new CultureInfo("es-ES"));

                return DdNombre;
            }
            else
            {
                return null;

            }

        }


    }


}