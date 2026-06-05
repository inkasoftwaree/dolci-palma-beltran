using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Mozo.Comun.Helper.Global
{
    public static partial class Glo
    {
        public static bool In<T>(this T obj, params T[] args)
        {
            return args.Contains(obj);
        }

        public static string Mayuscula(this object XobjValue)
        {
            if (XobjValue.NoNulo() == false)
            {
                return null;
            }
            return Convert.ToString(XobjValue).Trim().ToUpper();
        }


        public static string Minuscula(this object XobjValue)
        {
            if (XobjValue.NoNulo() == false)
            {
                return null;
            }
            return Convert.ToString(XobjValue).Trim().ToLower();

        }


        public static string[] StringToParagraph(this string Txt, string TxSeparate = null)
        {
            string[] lines;
            if (TxSeparate == null)
            {
                lines = Txt.Split(
                    new[] { "\r\n", "\r", "\n" },
                    StringSplitOptions.None
                );
            }
            else
            {
                lines = Txt.Split(
                                   new[] { TxSeparate },
                                   StringSplitOptions.None
                               );
            }
            return lines;
        }
        public static string NombresAltasYBajas(this object XobjValue)
        {
            if (XobjValue.NoNulo() == false)
            {
                return null;
            }
            StringBuilder s = new StringBuilder();
            String[] cadenas = Convert.ToString(XobjValue).Minuscula().Split(Convert.ToChar(" "));
            for (int i = 0; i < cadenas.Length; i++)
            {
                if (cadenas[i].Length <= 2 || cadenas[i].Trim() == "del")
                {
                    s.Append(string.Concat(cadenas[i].Trim(), " "));
                }
                else
                {
                    s.Append(string.Concat(cadenas[i].Substring(0, 1).ToUpper(), cadenas[i].Substring(1).Trim(), " "));

                }
            }
            return s.ToString().Trim();
        }

        public static string PriLetraMayuscula(this object XobjValue)
        {
            if (XobjValue.NoNulo() == false)
            {
                return null;
            }
            return System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(XobjValue.Text().ToLower());

        }

        public static string SinAcento(this object XobjValue)
        {
            if (XobjValue.NoNulo() == false)
            {
                return null;
            }

            string TX_BUSCA = (string)XobjValue;
            TX_BUSCA = TX_BUSCA.Replace("Á", "A");
            TX_BUSCA = TX_BUSCA.Replace("É", "E");
            TX_BUSCA = TX_BUSCA.Replace("Í", "I");
            TX_BUSCA = TX_BUSCA.Replace("Ó", "O");
            TX_BUSCA = TX_BUSCA.Replace("Ú", "U");
            //ÀÈÌÒÙ
            TX_BUSCA = TX_BUSCA.Replace("À", "A");
            TX_BUSCA = TX_BUSCA.Replace("È", "E");
            TX_BUSCA = TX_BUSCA.Replace("Ì", "I");
            TX_BUSCA = TX_BUSCA.Replace("Ò", "O");
            TX_BUSCA = TX_BUSCA.Replace("Ù", "U");

            TX_BUSCA = TX_BUSCA.Replace("á", "a");
            TX_BUSCA = TX_BUSCA.Replace("é", "e");
            TX_BUSCA = TX_BUSCA.Replace("í", "i");
            TX_BUSCA = TX_BUSCA.Replace("ó", "o");
            TX_BUSCA = TX_BUSCA.Replace("ú", "u");

            XobjValue = TX_BUSCA;
            return Convert.ToString(XobjValue).Trim();
        }



        public static string Text(this object XobjValue, int QtCaracter = 0)
        {
            if (XobjValue.NoNulo() == false)
            {
                return null;
            }
            if (QtCaracter > 0 & Convert.ToString(XobjValue).Length > QtCaracter)
            {
                XobjValue = Convert.ToString(XobjValue).Substring(0, QtCaracter) + "...";
            }
            return Convert.ToString(XobjValue).Trim();
        }



        //public static string Text(this System.Web.HttpContext pr, string TXKEY)
        //{
        //    string XobjValue = Text(pr.Session[TXKEY]);      
        //    return XobjValue;
        //}

        //public static string Text(this SqlParameter pr, string TXCOLUMNA)
        //{
        //    string XobjValue = Text(pr.Value);
        //    return XobjValue;
        //}

        public static string Text(this DateTime? pr, string TXFORMATO)
        {
            if (pr != null)
            {
                return pr.Value.ToString(TXFORMATO);

            }
            else { return null; }
        }

        public static string Text(this IDataReader dr, string TXCOLUMNA)
        {
            string XobjValue = Text(dr[TXCOLUMNA]);
            return XobjValue;
        }

        //public static string Text(this SqlDataReader dr, string TXCOLUMNA, bool FlTraslado = false)
        //{
        //    string XobjValue = Text(dr[TXCOLUMNA]);
        //    if (FlTraslado == true)
        //    {
        //        XobjValue = Traslado(XobjValue);
        //    }
        //    return XobjValue;
        //}


        public static string Text(this DataRowView dr, string TXCOLUMNA)
        {
            string XobjValue = Text(dr[TXCOLUMNA]);
            return XobjValue;
        }

        public static string Text(this DataRow dr, string TXCOLUMNA)
        {
            string XobjValue = Text(dr[TXCOLUMNA]);
            return XobjValue;
        }


        public static string Text(this IDictionary dr, string TXCOLUMNA)
        {
            string XobjValue = Text(dr[TXCOLUMNA]);
            return XobjValue;
        }




        public static string CerosIzquierda(this object obj, int QT_CEROS)
        {
            string tx = Text(obj);
            if (tx == null)
            {
                string temp = "";
                return string.Concat(temp.PadLeft(QT_CEROS, Convert.ToChar("0")), "0");
            }
            else
            {
                return tx.PadLeft(QT_CEROS, Convert.ToChar("0"));
            }
        }


        public static string Traslado(string XstrCad)
        {
            string strResp = "";
            if (XstrCad != null)
            {
                strResp = XstrCad;
                strResp = strResp.Replace("á", "&#225;");
                strResp = strResp.Replace("é", "&#233;");
                strResp = strResp.Replace("í", "&#237;");
                strResp = strResp.Replace("ó", "&#243;");
                strResp = strResp.Replace("ú", "&#250;");
                strResp = strResp.Replace("ñ", "&#241;");
                strResp = strResp.Replace("Ñ", "&#209;");
                strResp = strResp.Replace("ü", "&#252;");
                strResp = strResp.Replace("Ü", "&#220;");
                strResp = strResp.Replace("'", "&#96;");
                strResp = strResp.Replace("Á", "&#193;");
                strResp = strResp.Replace("É", "&#201;");
                strResp = strResp.Replace("Í", "&#205;");
                strResp = strResp.Replace("Ó", "&#211;");
                strResp = strResp.Replace("Ú", "&#218;");
                strResp = strResp.Replace("°", "&#176;");
                strResp = strResp.Replace("º", "&#186;");
                //strResp = strResp.Replace("""", "&quot;");
                strResp = strResp.Replace("{", "&#123;");
                strResp = strResp.Replace("}", "&#125;");
                strResp = strResp.Replace(":", "&#58;");
                strResp = strResp.Replace(".", "&#46;");
            }
            else
            {
                strResp = "";
            }
            return strResp;
        }



        static Dictionary<string, string> foreign_characters = new Dictionary<string, string>
    {
        { "äæǽ", "ae" },
        { "öœ", "oe" },
        { "ü", "ue" },
        { "Ä", "Ae" },
        { "Ü", "Ue" },
        { "Ö", "Oe" },
        { "ÀÁÂÃÄÅǺĀĂĄǍΑΆẢẠẦẪẨẬẰẮẴẲẶА", "A" },
        { "àáâãåǻāăąǎªαάảạầấẫẩậằắẵẳặа", "a" },
        { "Б", "B" },
        { "б", "b" },
        { "ÇĆĈĊČ", "C" },
        { "çćĉċč", "c" },
        { "Д", "D" },
        { "д", "d" },
        { "ÐĎĐΔ", "Dj" },
        { "ðďđδ", "dj" },
        { "ÈÉÊËĒĔĖĘĚΕΈẼẺẸỀẾỄỂỆЕЭ", "E" },
        { "èéêëēĕėęěέεẽẻẹềếễểệеэ", "e" },
        { "Ф", "F" },
        { "ф", "f" },
        { "ĜĞĠĢΓГҐ", "G" },
        { "ĝğġģγгґ", "g" },
        { "ĤĦ", "H" },
        { "ĥħ", "h" },
        { "ÌÍÎÏĨĪĬǏĮİΗΉΊΙΪỈỊИЫ", "I" },
        { "ìíîïĩīĭǐįıηήίιϊỉịиыї", "i" },
        { "Ĵ", "J" },
        { "ĵ", "j" },
        { "ĶΚК", "K" },
        { "ķκк", "k" },
        { "ĹĻĽĿŁΛЛ", "L" },
        { "ĺļľŀłλл", "l" },
        { "М", "M" },
        { "м", "m" },
        { "ÑŃŅŇΝН", "N" },
        { "ñńņňŉνн", "n" },
        { "ÒÓÔÕŌŎǑŐƠØǾΟΌΩΏỎỌỒỐỖỔỘỜỚỠỞỢО", "O" },
        { "òóôõōŏǒőơøǿºοόωώỏọồốỗổộờớỡởợо", "o" },
        { "П", "P" },
        { "п", "p" },
        { "ŔŖŘΡР", "R" },
        { "ŕŗřρр", "r" },
        { "ŚŜŞȘŠΣС", "S" },
        { "śŝşșšſσςс", "s" },
        { "ȚŢŤŦτТ", "T" },
        { "țţťŧт", "t" },
        { "ÙÚÛŨŪŬŮŰŲƯǓǕǗǙǛŨỦỤỪỨỮỬỰУ", "U" },
        { "ùúûũūŭůűųưǔǖǘǚǜυύϋủụừứữửựу", "u" },
        { "ÝŸŶΥΎΫỲỸỶỴЙ", "Y" },
        { "ýÿŷỳỹỷỵй", "y" },
        { "В", "V" },
        { "в", "v" },
        { "Ŵ", "W" },
        { "ŵ", "w" },
        { "ŹŻŽΖЗ", "Z" },
        { "źżžζз", "z" },
        { "ÆǼ", "AE" },
        { "ß", "ss" },
        { "Ĳ", "IJ" },
        { "ĳ", "ij" },
        { "Œ", "OE" },
        { "ƒ", "f" },
        { "ξ", "ks" },
        { "π", "p" },
        { "β", "v" },
        { "μ", "m" },
        { "ψ", "ps" },
        { "Ё", "Yo" },
        { "ё", "yo" },
        { "Є", "Ye" },
        { "є", "ye" },
        { "Ї", "Yi" },
        { "Ж", "Zh" },
        { "ж", "zh" },
        { "Х", "Kh" },
        { "х", "kh" },
        { "Ц", "Ts" },
        { "ц", "ts" },
        { "Ч", "Ch" },
        { "ч", "ch" },
        { "Ш", "Sh" },
        { "ш", "sh" },
        { "Щ", "Shch" },
        { "щ", "shch" },
        { "ЪъЬь", "" },
        { "Ю", "Yu" },
        { "ю", "yu" },
        { "Я", "Ya" },
        { "я", "ya" },
    };

        //public static char RemoveDiacritics(this char c)
        //{
        //    foreach (KeyValuePair<string, string> entry in foreign_characters)
        //    {
        //        if (entry.Key.IndexOf(c) != -1)
        //        {
        //            return entry.Value[0];
        //        }
        //    }
        //    return c;
        //}

        public static string RemoveDiacritics(this string s)
        {
            //StringBuilder sb = new StringBuilder ();
            string text = "";


            foreach (char c in s)
            {
                int len = text.Length;

                foreach (KeyValuePair<string, string> entry in foreign_characters)
                {
                    if (entry.Key.IndexOf(c) != -1)
                    {
                        text += entry.Value;
                        break;
                    }
                }

                if (len == text.Length)
                {
                    text += c;
                }
            }
            return text;
        }

        public static string RestringeASCII(this string s, int tamano = -1)
        {
            s = s.Replace("  ", " ");
            s = s.Replace("   ", " ");
            s = s.Replace("    ", " ");
            s = s.Replace("     ", " ");
            s = s.Replace("      ", " ");
            s = s.Replace("       ", " ");
            byte[] asciiBytes = Encoding.ASCII.GetBytes(s);
            StringBuilder p = new StringBuilder();

            foreach (int c in asciiBytes)
            {
                if (c >= 48 && c <= 57)
                {
                    p.Append((char)c);

                }
                if (c >= 65 && c <= 90)
                {
                    p.Append((char)c);

                }
                if (c >= 97 && c <= 122)
                {
                    p.Append((char)c);

                }
                if (c == 32)
                {
                    p.Append((char)c);
                }
            }

            if (tamano != -1 && p.Length > tamano)
            {
                p.Remove(tamano, (p.Length - tamano));
            }

            return p.ToString();
        }



    }
}
