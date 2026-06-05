using Mozo.BlSoporte.Model;
using Mozo.DaSoporte.Interface.Entity;

namespace Mozo.AppSoporte.Mappers
{
    public class SoporteCorreoMapper
    {
        public string HTML(BeSoporte SOPORTE)
        {
            BL_SUB_TIPO BL_SUB_TIPO = new BL_SUB_TIPO();
            BE_SUB_TIPO SUB_TIPO = new BE_SUB_TIPO();
            SUB_TIPO.CoGrupo = Dame_Entero(SOPORTE.CoGrupo);
            List<BE_SUB_TIPO> r = BL_SUB_TIPO.LST_CLASIFICACION(SUB_TIPO);
            BE_SUB_TIPO texto = r.Find(p => p.ID_SUB_TIPO == SOPORTE.CoSubClasificacion);
            SOPORTE.NoSoporteDetalle = (r.Find(p => p.ID_SUB_TIPO == SOPORTE.CoSubClasificacion)).TX_SUB_TIPO;

            StringBuilder sb = new StringBuilder();
            string TX_SOPORTE_DETALLE_ = "";
            foreach (BE_SOPORTE_DETALLE i in SOPORTE.SOPORTE_DETALLE_COL)
            {
                if ((string.IsNullOrEmpty(TX_SOPORTE_DETALLE_)))
                    TX_SOPORTE_DETALLE_ = i.TxDetalle;
                else
                    TX_SOPORTE_DETALLE_ = string.Format("{0} {1} {2}", TX_SOPORTE_DETALLE_, ", ", i.TxDetalle);
            }

            if (!string.IsNullOrEmpty(TX_SOPORTE_DETALLE_))
                SOPORTE.NoSoporteDetalle = string.Format("{0} {1} {2}", SOPORTE.NoSoporteDetalle, " - ", TX_SOPORTE_DETALLE_);

            sb.Append("<table style='font-family: Arial;font-size: 10pt;align='left;' cellspacing=2 width=600 border=0>");
            sb.Append("<tr >");
            sb.Append("<td style='font-family: Arial;font-size: 14pt;' colspan=6 align=center><b>" + Traslado("Formato de Atención") + "</b></td>");
            sb.Append("</tr>");
            sb.Append("<tr >");
            sb.Append("<td style='font-family: Arial;font-size: 14pt;' colspan=6 align=center><b>" + Traslado(SOPORTE.NoTipoSoporte) + "</b></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");

            sb.Append("<tr>");
            sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;'>" + Traslado("Ticket N°") + "</td>");
            sb.Append("<td style='BORDER: 1px solid #D4E0EE' >" + SOPORTE.CoSoporte.ToString("0000000") + "</td>");
            sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;'  >Fecha Registro</td>");
            sb.Append("<td style='BORDER: 1px solid #D4E0EE;' align='right' colspan=3 >" + Fecha(SOPORTE.FeIngreso) + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");
            sb.Append("<tr>");
            sb.Append("<td style='font-size: 12pt;' colspan=6 align='center' ><b>" + Traslado("Datos del Usuario") + "</b></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");
            sb.Append("<tr>");
            sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;' colspan=2 >Nombres y Apellidos</td>");
            sb.Append("<td style='BORDER: 1px solid #D4E0EE' colspan=4 >" + Traslado(SOPORTE.TX_USU_ATENDIDO) + "</td>");
            sb.Append("</tr>");
            sb.Append("<tr>");
            sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;' colspan=2>" + Traslado("Unidad Organizacional") + "</td>");
            sb.Append("<td style='BORDER: 1px solid #D4E0EE' colspan=4>" + Traslado(SOPORTE.NoArea) + "</td>");
            sb.Append("</tr>");

            sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");

            sb.Append("<tr>");
            sb.Append("<td style='font-size: 12pt;' colspan=6 align='center' ><b>" + Traslado("Datos del(a) " + SOPORTE.NoTipoSoporte) + "</b></td>");
            sb.Append("</tr>");
            sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");

            sb.Append("<tr>");
            sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;' colspan=2>" + Traslado("Clasificación") + "</td>");
            sb.Append("<td style='BORDER: 1px solid #D4E0EE' colspan=4>" + Traslado(SOPORTE.NoSoporteDetalle) + "</td>");
            sb.Append("</tr>");

            if (!Dame_Texto(SOPORTE.TxProblema) == null)
            {
                sb.Append("<tr>");
                sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;' colspan=2>" + Traslado("Descripción") + "</td>");
                sb.Append("<td style='BORDER: 1px solid #D4E0EE' colspan=4>" + Traslado(SOPORTE.TxProblema) + "</td>");
                sb.Append("</tr>");
            }

            if (SOPORTE.CoEstReg == 1)
            {
                sb.Append("<tr>");
                sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;' colspan=2 >" + Traslado("Solución") + "</td>");
                sb.Append("<td style='BORDER: 1px solid #D4E0EE' colspan=4>" + Traslado(SOPORTE.TxSoporte) + "</td>");
                sb.Append("</tr>");
            }

            sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");
            if (!Dame_Texto(SOPORTE.NoCcp) == null)
            {
                sb.Append("<tr>");
                sb.Append("<td style='font-size: 12pt;' colspan=6 align='center' ><b>" + Traslado("Datos del equipo atendido") + "</b></td>");
                sb.Append("</tr>");
                sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");
                sb.Append("<tr>");
                sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;'>" + Traslado("C.C.P.") + "</td>");
                sb.Append("<td style='BORDER: 1px solid #D4E0EE' colspan=5 >" + Traslado(SOPORTE.NoCcp) + "</td>");
                sb.Append("</tr>");
            }

            if (SOPORTE.CoEstReg == 1)
            {
                sb.Append("<tr>");
                sb.Append("<td style='HEIGHT: 25px;' colspan=6  ></td>");
                sb.Append("</tr>");

                sb.Append("<tr>");
                sb.Append("<td style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3; ' colspan=2  >" + Traslado("Especialista Asignado") + "</td>");
                sb.Append("<td style='BORDER: 1px solid #D4E0EE' colspan=4>" + Traslado(SOPORTE.TX_USU_ASIGNADO) + "</td>");
                sb.Append("</tr>");
            }
            else
            {
                sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>");
                sb.Append("<tr>");
                // sb.Append("<td align='center' style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;' colspan=6  >" & Traslado("En breves momentos un personal de soporte tecnico lo visitara") & "</td>") 'Comentado por mramose 13/06/2014
                sb.Append("<td align='center' style='BORDER: 1px solid #d3e3f3; BACKGROUND-COLOR: #d3e3f3;' colspan=6  >" + Traslado("Estimado Usuario su solicitud ha sido recibida y está siendo atendida de acuerdo al número de ticket generado....GRACIAS") + "</td>"); // Agregado por mramose 13/06/2014
                sb.Append("</tr>");
            }

            // If SOPORTE.vista_previa = True Then
            // sb.Append("<tr><td style='HEIGHT: 15px;' colspan=6></td></tr>")
            // sb.Append("<tr>")
            // sb.Append("<td align='center' colspan=6 ><input style=""BORDER: #76AFC5 thin solid; COLOR: #FFFFFF; FONT-FAMILY: Arial; BACKGROUND-COLOR: #3D76BC"" type=button onclick=""EnviarCorreo('" & dr("CoSoporte").ToString & "');"" value='ENVIAR CORREO' /></td>")
            // sb.Append("</tr>")
            // End If

            // sb.Append("</table>")

            // If SOPORTE.vista_previa = True Then
            // sb.Append("<script>function EnviarCorreo(CoSoporte){var xmlhttp = new ActiveXObject(""Microsoft.XMLHTTP"");xmlhttp.open(""GET"", ""Funciones_.aspx?funcion=EnviarCorreo&CoSoporte="" + CoSoporte , false);xmlhttp.send("""");alert('Correo enviado'); window.close(); }</script>")
            // ' sb.Append("<script>function EnviarCorreo(CoSoporte){alert(CoSoporte);}</script>")
            // End If
            return sb.ToString();
        }

        public string Vista_Previa(BE_SOPORTE param)
        {
            return (HTML(param));
        }

        public void Enviar(BE_SOPORTE SOPORTE)
        {
            BL_SOPORTE BL_SOPORTE = new BL_SOPORTE();
            try
            {
                System.Text.StringBuilder sbEmail = new System.Text.StringBuilder("");
                if (!Dame_Texto(SOPORTE.TX_EMAIL_ATENDIDO) == null)
                    sbEmail.Append(SOPORTE.TX_EMAIL_ATENDIDO + ",");
                if (!Dame_Texto(SOPORTE.TX_EMAIL_ASIGNADO) == null)
                    sbEmail.Append(SOPORTE.TX_EMAIL_ASIGNADO + ",");
                if (!Dame_Texto(SOPORTE.TX_EMAIL_REGISTRO) == null)
                    sbEmail.Append(SOPORTE.TX_EMAIL_REGISTRO + ",");
                Correo_WEB_DAV o_mail = new Correo_WEB_DAV();

                o_mail.NO_PARA = sbEmail.ToString();
                o_mail.NO_IDGRUPO = Convert.ToString(SOPORTE.CoGrupo);
                o_mail.TX_ASUNTO = Traslado("Ticket Nro " + SOPORTE.CoSoporte);
                o_mail.TX_CONTENIDO = HTML(SOPORTE);
                // o_mail.NO_PARA = SOPORTE.TX_EMAIL_ATENDIDO
                o_mail.Enviar();

                BL_SOPORTE.I_CERRAR_CORREO(SOPORTE);
            }


            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                BL_SOPORTE.DISPOSE();
                BL_SOPORTE = null/* TODO Change to default(_) if this is not a reference type */;
            }
        }
    }
}