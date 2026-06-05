using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Mozo.Comun.Helper.Global
{
    public static partial class Glo
    {

        public static decimal Deci(this IDataReader dr, string TXCOLUMNA)
        {
            decimal XobjValue = Deci(dr[TXCOLUMNA]);
            return XobjValue;
        }



        private static int Num(this object XobjValue)
        {
            if (object.ReferenceEquals(XobjValue, System.DBNull.Value))
            {
                return 0;
            }
            else if (XobjValue == null)
            {
                return 0;
            }
            else if (XobjValue.ToString().Trim().Equals(""))
            {
                return 0;
            }
            return Convert.ToInt32(XobjValue);
        }


        public static decimal Deci(this object XobjValue)
        {
            if (object.ReferenceEquals(XobjValue, DBNull.Value))
            {
                return 0;
            }
            else if (XobjValue == null)
            {
                return 0;
            }
            else if (XobjValue.ToString().Trim().Equals(""))
            {
                return 0;
            }
            CultureInfo r = new CultureInfo("es-PE");
            r.NumberFormat.CurrencyDecimalSeparator = ".";
            r.NumberFormat.CurrencyGroupSeparator = ".";
            r.NumberFormat.NumberDecimalSeparator = ".";
            r.NumberFormat.PercentDecimalSeparator = ".";
            System.Threading.Thread.CurrentThread.CurrentCulture = r;
            decimal val = 0;
            decimal.TryParse(XobjValue.ToString(), out val);
            return val;
            //return (decimal)XobjValue;
        }



        //public static int Num(this SqlParameter pr)
        //{
        //    int XobjValue = Numero(pr.Value);
        //    return XobjValue;
        //}

        public static int Num(this IDataReader dr, string TXCOLUMNA)
        {
            int XobjValue = Numero(dr[TXCOLUMNA]);
            return XobjValue;
        }
        //public static int Num(this SqlDataReader dr, string TXCOLUMNA)
        //{
        //    int XobjValue = Numero(dr[TXCOLUMNA]);
        //    return XobjValue;
        //}

        //public static float Decimal(this SqlDataReader dr, string TXCOLUMNA)
        //{
        //    int XobjValue = Numero(dr[TXCOLUMNA]);
        //    return XobjValue;
        //}

        public static int Num(this DataRowView dr, string NoColumm)
        {
            int XobjValue = Numero(dr[NoColumm]);
            return XobjValue;
        }

        public static int Num(this DataRow dr, string NoColumm)
        {
            int XobjValue = Numero(dr[NoColumm]);
            return XobjValue;
        }


        public static int Num(this IDictionary dr, string NoColumm)
        {
            int XobjValue = Numero(dr[NoColumm]);
            return XobjValue;
        }

        public static int Num(this string tx)
        {
            int XobjValue = Numero(tx);
            return XobjValue;
        }

        private static int Numero(object obj)
        {
            if (obj == System.DBNull.Value) { return 0; }
            else if (obj == null) { return 0; }
            else if (obj.ToString().Trim().Equals("")) { return 0; }
            if (obj.GetType().BaseType.FullName == "System.Enum") { return Convert.ToInt32(obj); }
            return int.Parse(obj.ToString());
        }

        public static bool EsNumero(this object obj)
        {
            int n;
            bool isNumeric = int.TryParse(obj.Text(), out n);
            return isNumeric;
        }

        //public static bool IsNumber(object obj)
        //{
        //    int n;
        //    bool isNumeric = int.TryParse(obj.Text(), out n);
        //    return isNumeric;
        //}

        //private static decimal Decimal(object obj)
        //{
        //    if (obj == System.DBNull.Value) { return 0; }
        //    else if (obj == null) { return 0; }
        //    else if (obj.ToString().Trim().Equals("")) { return 0; }      
        //    return decimal.Parse(obj.ToString());
        //}

    }

}
