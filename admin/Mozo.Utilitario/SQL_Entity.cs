using Mozo.Comun.Helper.Global;
using System;
using System.Data;
using System.Data.SqlClient;

// interface I_Entity_SQL_Server
//{
//    //Function ObtenerDR(ByVal cn As OracleConnection, ByVal nombreSP As String, ByVal ParamArray parametros() As OracleParameter) As OracleDataReader
//    SqlDataReader ObtenerDR(SqlConnection cn, string nombreSP, params SqlParameter[] parametros);
//    //DataTable ObtenerDT(string nombreSP, params SqlParameter[] parametros);
//    //DataSet ObtenerDS(string nombreSP, params SqlParameter[] parametros);
//    int EjecutarQR(string nombreSP, params SqlParameter[] parametros);
//    object EjecutarES(string nombreSP, params SqlParameter[] parametros);
//}

//<Transaction(TransactionOption.Supported), JustInTimeActivation(True), Synchronization(System.EnterpriseServices.SynchronizationOption.Required)> _
//   Inherits ServicedComponent
public class SQL_Entity : IDisposable
{
    public string NoCadenaConexion { get; set; }
    public string NoEsquema { get; set; }
    public string NoBaseDatos { get; set; }
    public string NoProcedimiento { get; set; }
    //  <AutoComplete()> _
    public SqlDataReader ObtenerDR(SqlConnection cn, string nombreSP, params SqlParameter[] parametros)
    {
        try
        {
            NoProcedimiento = nombreSP;
            SqlDataReader result = SQL_Helper.ExecuteReader(cn, CommandType.StoredProcedure, NoEsquema + "." + nombreSP, parametros);
            return result;
        }
        catch (SqlException ex)
        {
            ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
            ex.Data.Add("BD_CONSULTA_ORIGEN", GET_SENTENCIA_SQL(nombreSP, parametros));
            throw ex;
        }
        catch (Exception e)
        {
            e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
            e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
            throw e;
        }
    }

    // <AutoComplete()> _
    //public DataTable I_Entity_SQL_Server.ObtenerDT(string nombreSP, params SqlParameter[] parametros)
    //{
    //    NOMBRE_PROCEDIMIENTO_ = nombreSP;
    //    SqlConnection cn = new SqlConnection(NoCadenaConexion);
    //    try {
    //        DataTable result = SQL_Helper.ExecuteDataTable(cn, CommandType.StoredProcedure, NoEsquema + "." + nombreSP, parametros);
    //        return result;
    //    } catch (SqlException ex) {
    //        ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
    //        ex.Data.Add("BD_CONSULTA_ORIGEN", GET_SENTENCIA_SQL(nombreSP, parametros));
    //        throw ex;
    //    } catch (Exception e) {
    //        e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
    //        e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
    //        throw e;
    //    } finally {
    //        cn.Close();
    //        cn.Dispose();
    //        cn = null;
    //    }
    //}

    //<AutoComplete()> _
    //public DataSet I_Entity_SQL_Server.ObtenerDS(string nombreSP, params SqlParameter[] parametros)
    //{
    //    NOMBRE_PROCEDIMIENTO_ = nombreSP;
    //    SqlConnection cn = new SqlConnection(NoCadenaConexion);
    //    try {
    //        DataSet result = SQL_Helper.ExecuteDataset(cn, CommandType.StoredProcedure, NoEsquema + "." + nombreSP, parametros);
    //        return result;
    //    } catch (SqlException ex) {
    //        ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
    //        ex.Data.Add("BD_CONSULTA_ORIGEN", GET_SENTENCIA_SQL(nombreSP, parametros));
    //        throw ex;
    //    } catch (Exception e) {
    //        e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
    //        e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
    //        throw e;
    //    } finally {
    //        cn.Close();
    //        cn.Dispose();
    //        cn = null;
    //    }
    //}

    //    <AutoComplete()> _
    public int EjecutarQR(string nombreSP, params SqlParameter[] parametros)
    {
        NoProcedimiento = nombreSP;
        SqlConnection cn = new SqlConnection(NoCadenaConexion);
        try
        {
            int result = SQL_Helper.ExecuteNonQuery(cn, CommandType.StoredProcedure, NoEsquema + "." + nombreSP, parametros);
            return result;
        }
        catch (SqlException ex)
        {
            ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
            ex.Data.Add("BD_CONSULTA_ORIGEN", GET_SENTENCIA_SQL(nombreSP, parametros));
            throw ex;
        }
        catch (Exception e)
        {
            e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
            e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
            throw e;
        }
        finally
        {
            cn.Close();
            cn.Dispose();
            cn = null;
        }
    }
    public int EjecutarQRTx(SqlTransaction objTransaction, string nombreSP, params SqlParameter[] parametros)
    {
        //Implements IEntity.EjecutarQR
        NoProcedimiento = nombreSP;
        int result = SQL_Helper.ExecuteNonQuery(objTransaction, CommandType.StoredProcedure, NoEsquema + "." + nombreSP, parametros);
        return result;
    }

    public int EjecutarQRTx(SqlConnection objConection, string nombreSP, params SqlParameter[] parametros)
    {
        //Implements IEntity.EjecutarQR
        NoProcedimiento = nombreSP;
        int result = SQL_Helper.ExecuteNonQuery(objConection, CommandType.StoredProcedure, NoEsquema + "." + nombreSP, parametros);
        return result;
    }

    //   <AutoComplete()> _
    public object EjecutarESstr(string nombreSP, params SqlParameter[] parametros)
    {
        NoProcedimiento = nombreSP;
        SqlConnection cn = new SqlConnection(NoCadenaConexion);
        try
        {
            object result = SQL_Helper.ExecuteScalar(cn, CommandType.StoredProcedure, NoEsquema + "." + nombreSP, parametros);
            return result;
        }
        catch (SqlException ex)
        {
            ex.Data.Add("TIPO_ERROR", "BASE_DE_DATOS");
            ex.Data.Add("BD_CONSULTA_ORIGEN", GET_SENTENCIA_SQL(nombreSP, parametros));
            throw ex;
        }
        catch (Exception e)
        {
            e.Data.Add("TIPO_ERROR", "CAPA_DATOS");
            e.Data.Add("BD_CONSULTA_ORIGEN", nombreSP);
            throw e;
        }
        finally
        {
            cn.Close();
            cn.Dispose();
            cn = null;
        }
    }

    public SQL_Entity(string _NoCadenaConexion)
    {
        NoCadenaConexion = _NoCadenaConexion;
    }


    //Destruir objetos
    private bool disposed = false;
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    public virtual void Dispose(bool disposing)
    {
        if (disposed) return;

        if (disposing)
        {
            //Objetos Administrados

        }
        //Objetos No Administrados, Establecer campos grandes como Null.
        NoCadenaConexion = null;
        NoProcedimiento = null;
        NoProcedimiento = null;
        this.disposed = true;
    }

    ~SQL_Entity() { Dispose(false); }
    //Fin Destruir objetos

    public static string GET_SENTENCIA_SQL(string TX_STORE, SqlParameter[] prm)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder("");
        int i;
        for (i = 0; i <= prm.Length - 1; i++)
        {
            string coma = ",";
            if (i == prm.Length - 1)
            {
                coma = "";
            }
            if (prm[i] != null)
            {
                if (prm[i].Direction == ParameterDirection.Input | prm[i].Direction == ParameterDirection.InputOutput)
                {
                    sb.Append("'");
                    sb.Append(prm[i].Value.Text());
                    sb.Append("'" + coma);
                }
                else
                {
                    sb.Append("'_OUTPUT_'" + coma);
                }
            }
            else
            {
                sb.Append("'_NOTHING_'" + coma);
            }
        }
        return TX_STORE + ": " + sb.ToString();
    }
}

