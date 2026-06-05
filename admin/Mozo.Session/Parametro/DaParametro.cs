using System.Data;
using System.Data.SqlClient;
public class DaParametro : DaBase
{

    public SqlDataReader GetsActivo(SqlConnection cn, BeParametros c)
    {
        SqlParameter[] pr = new SqlParameter[2];
        pr[0] = new SqlParameter("CoEmpresa", SqlDbType.Int);
        pr[0].Value = c.CoEmpresa;
        return CnHelper.ObtenerDR(cn, "ParametrosGetsActivo", pr);
    }

    public DaParametro()
	{
        NoEsquema = eEsquemaBD.Maestros;
	}
}
