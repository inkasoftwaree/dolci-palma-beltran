using Mozo.BlSoporte.Model;
using Mozo.DaSoporte.Interface.Entity;

namespace Mozo.AppSoporte.Mappers
{

    public class ReporteMapper
    {
        DaReporte data;

        public List<BeSoporte> RptXls(BeSoporte c)
        {
            SqlConnection cn = new SqlConnection(NoCadenaConexion);
            List<BeSoporte> r = new List<BeSoporte>();
            SqlDataReader dr = null;
            try
            {
                dr = data.RptXls(cn, c);
                while (dr.Read())
                {
                    BeSoporte i = new BeSoporte();
                    i.CoGrupo = dr.Num("CoGrupo");
                    i.CoSoporte = dr.Num("CoSoporte");
                    i.CoClasificacion = dr.Num("CoClasificacion");
                    i.CoSubClasificacion = dr.Num("CoSubClasificacion");
                    i.FeIngreso = dr.Text("FeIngreso");
                    i.FeCierre = dr.Text("FeCierre");
                    i.FeLimite = dr.Text("FeLimite");

                    i.CoUsuarioRegistro = dr.Num("CoUsuCre");
                    i.CoUsuarioAsignado = dr.Num("CoUsuarioAsignado");
                    i.NoArea = dr.Text("TX_UNI_ORG");
                    i.TxProblema = dr.Text("TxProblema");
                    i.TxSoporte = dr.Text("TxSoporte");
                    i.NoGrupo = dr.Text("NoGrupo");
                    i.CoEstReg = dr.Num("CoEstReg");
                    i.CoTipoSoporte = dr.Num("CoTipoSoporte");
                    i.NoTipoSoporte = dr.Text("NoTipoSoporte");
                    i.NoUsuarioRegistro = dr.Text("NoUsuarioRegistro");
                    i.NoUsuarioAsignado = dr.Text("NoUsuarioAsignado");
                    i.NoUsuarioAtendido = dr.Text("NoUsuarioAtendido");
                    i.NoDuracion = dr.Text("NoDuracion");
                    i.NoEstado = dr.Text("NoEstado");
                    i.NoCcp = dr.Text("NoCcp");
                    i.NoClasificacion = dr.Text("NoClasificacion");
                    i.NoSubClasificacion = dr.Text("NoSubClasificacion");
                    i.NoSoporteDetalle = dr.Text("NoSoporteDetalle");
                    i.NoDocumento = dr.Text("NoDocumento");
                    i.NoRutaArchivo = dr.Text("NoRutaArchivo");
                    r.Add(i);
                }
                r.Sort(new Sorter<BeSoporte>("CoSoporte ASC"));
                return r;
            }
            finally
            {
                pCloseDR(cn, dr);
            }
        }

        public StringBuilder RptXls2(BeSoporte c)
        {
            SqlConnection cn = new SqlConnection(NoCadenaConexion);
            SqlDataReader dr = null;
            try
            {
                dr = data.RptXls(cn, c);

                StringBuilder sb = new StringBuilder();

                sb.Append("<html xmlns:o='urn:schemas-microsoft-com:office:office' ");
                sb.Append("xmlns:x='urn:schemas-microsoft-com:office:excel' ");
                sb.Append("xmlns='http://www.w3.org/TR/REC-html40\'>");
                sb.Append("<head>");
                sb.Append("<meta http-equiv=Content-Type content='text/html; charset=windows-1252'>");
                sb.Append("<meta name=ProgId content=Excel.Sheet>");
                sb.Append("<meta name=Generator content='Microsoft Excel 9'><!--[if gte mso 9]>");
                sb.Append("<head>");
                sb.Append("<meta http-equiv=Content-Type content='text/html; charset=windows-1252'>");
                sb.Append("<meta name=ProgId content=Excel.Sheet>");
                sb.Append("<meta name=Generator content='Microsoft Excel 9'><!--[if gte mso 9]>");

                sb.Append("<!--[if gte mso 9]><xml>");
                sb.Append("<o:DocumentProperties>");
                sb.Append("<o:Subject>Reporte</o:Subject>");
                sb.Append("<o:Author>Mozo</o:Author>");
                sb.Append("<o:LastAuthor>Mozo</o:LastAuthor>");
                sb.Append("<o:Created>Hoy Horas </o:LastPrinted>");
                sb.Append("<o:Company>Mozo</o:Company>");
                sb.Append("<o:Version>1.0</o:Version>");
                sb.Append("</o:DocumentProperties>");
                sb.Append("</xml><![endif]-->");


                sb.Append("</head>");
                sb.Append("<body link=blue vlink=purple>");
                sb.Append("<table>");













                sb.Append("<thead>");
                sb.Append("<tr>");
                sb.Append("<th>N</th>");
                sb.Append("<th>GRUPO</th>");
                sb.Append("<th>FECHA INGRESO</th>");
                sb.Append("<th>FECHA CIERRE</th>");
                sb.Append("<th>FECHA LIMITE</th>");
                sb.Append("<th>UNIDAD ORGANICA</th>");
                sb.Append("<th>USUARIO ATENDIDO</th>");
                sb.Append("<th>CLASIFICACION</th>");
                sb.Append("<th>PROBLEMA NO PARAMETRADO</th>");
                sb.Append("<th>SOPORTE</th>");
                sb.Append("<th>TIPO DE SOPORTE</th>");
                sb.Append("<th>ESTADO SOPORTE</th>");
                sb.Append("<th>ESPECIALISTA</th>");
                sb.Append("<th>DURACION</th>");
                sb.Append("<th>CCP</th>");
                sb.Append("</tr>");
                sb.Append("</thead>");
                //string tx_color = "";
                //string tx_color_fuente = "";
                sb.Append("<tbody>");
                while (dr.Read())
                {
                    sb.Append("<tr>");
                    sb.Append("<td>" + dr.Text("CoSoporte", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoGrupo", true) + "</td>");
                    sb.Append("<td>" + dr.Text("FeIngreso", true) + "</td>");
                    sb.Append("<td>" + dr.Text("FeCierre", true) + "</td>");
                    sb.Append("<td>" + dr.Text("FeLimite", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoArea", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoUsuarioAtendido", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoClasificacion", true) + "-" + dr.Text("NoSubClasificacion", true) + ": " + dr.Text("NoSoporteDetalle", true) + "</td>");
                    sb.Append("<td>" + dr.Text("TxProblema", true) + "</td>");
                    sb.Append("<td>" + dr.Text("TxSoporte", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoTipoSoporte", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoEstado", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoUsuarioAsignado", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoDuracion", true) + "</td>");
                    sb.Append("<td>" + dr.Text("NoCcp", true) + "</td>");
                    sb.Append("</tr>");
                }
                sb.Append("</tbody>");


                sb.Append("</table>");
                sb.Append("</body>");
                sb.Append("</html>");
                return sb;
            }
            finally
            {
                pCloseDR(cn, dr);
            }
        }

    
    }
}