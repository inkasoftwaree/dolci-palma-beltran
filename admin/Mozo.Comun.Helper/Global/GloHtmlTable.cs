using Microsoft.AspNetCore.Html;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
//using System.Web.WebPages;
//<HideModuleName()> <AttributeUsage(AttributeTargets.All)> _
namespace Mozo.Comun.Helper.Global
{
    public static partial class Glo
    {
        private static int _QTREGISTROPORPAGINA = 10;
        private static int _QTPAGINAPORDEFECTO = 6;
        private static int _QTREGISTRO = 0;
        private static int _QTPAGINAENCONTRADA = 0;
        private static int _NUPAGINAACTUAL = -1;
        //private static bool FLSABANA = false;

        public static IEnumerable<t> Paginar<t>(this IEnumerable<t> source, int? __NUPAGINAACTUAL)
        {
            FLSABANA = false;
            _NUPAGINAACTUAL = __NUPAGINAACTUAL ?? default;
            if (_NUPAGINAACTUAL.Equals(-1)) { _NUPAGINAACTUAL = 0; }
            _QTREGISTRO = source.Count();
            _QTPAGINAENCONTRADA = (int)Math.Ceiling((decimal)_QTREGISTRO / _QTREGISTROPORPAGINA);
            IEnumerable<t> r = source.Skip((_NUPAGINAACTUAL) * _QTREGISTROPORPAGINA).Take(_QTREGISTROPORPAGINA).ToList();

            if (r.Count().Equals(0) & _NUPAGINAACTUAL > 0)
            {
                return source.Skip((_NUPAGINAACTUAL) * _QTREGISTROPORPAGINA).Take(_QTREGISTROPORPAGINA).ToList();
            }
            else
            {
                return r;
            }
        }

        public static List<t> Pagin<t>(this List<t> source, int? __NUPAGINAACTUAL)
        {
            FLSABANA = false;
            _NUPAGINAACTUAL = __NUPAGINAACTUAL ?? default;
            if (_NUPAGINAACTUAL.Equals(-1)) { _NUPAGINAACTUAL = 0; }
            _QTREGISTRO = source.Count;
            _QTPAGINAENCONTRADA = (int)Math.Ceiling((decimal)_QTREGISTRO / _QTREGISTROPORPAGINA);
            List<t> r = source.Skip((_NUPAGINAACTUAL) * _QTREGISTROPORPAGINA).Take(_QTREGISTROPORPAGINA).ToList();

            if (r.Count.Equals(0) & _NUPAGINAACTUAL > 0)
            {
                return source.Skip((_NUPAGINAACTUAL) * _QTREGISTROPORPAGINA).Take(_QTREGISTROPORPAGINA).ToList();
            }
            else
            {
                return r;
            }
        }

        public static List<BeOrden> ORDEN_COL { get; set; }

        public static bool FLSABANA { get; set; } = false;
        //public static void SetParametroPaginador(List<BE_ORDEN> _ORDEN_COL, bool _FLSABANA =false)  {       
        //    ORDEN_COL = _ORDEN_COL;
        //    FLSABANA = _FLSABANA;
        //}
        //private static string NOCAMPOAPLICADOORDEN = null;
        public static HtmlString ColumnaTablaOrdena(string TXTEXTO, string _TXCAMPO, string _TXORDEN, int _NUPRIORIDAD)
        {
            string ICONOORDEN = "<span style='float:right;' class='glyphicon glyphicon-sort-by-attributes'></span>";
            if (ORDEN_COL.Count == 0)
            {
                if (_TXCAMPO == "DESC")
                {
                    ICONOORDEN = "<span style='float:right;' class='glyphicon glyphicon-sort-by-attributes-alt'></span>";
                }
            }
            else
            {
                BeOrden itemOrden = ORDEN_COL.Find(x => x.property == _TXCAMPO);
                if (itemOrden != null)
                {
                    _TXORDEN = itemOrden.direction;
                    ICONOORDEN = itemOrden.directionImage;
                    _NUPRIORIDAD = itemOrden.priority;
                }
            }
            return new HtmlString(string.Concat("<th class='ordenatablafuncional' data-ordenatabla=\"{property:'", _TXCAMPO, "',direction:'", _TXORDEN, "',priority:", _NUPRIORIDAD, "}\" >", TXTEXTO, " ", ICONOORDEN, "</th>"));
            //return new HtmlString(string.Concat("<th class='ordenatablafuncional' data-ordenatabla=\"{property:'", _TXCAMPO, "',direction:'", _TXORDEN, "',priority:", _NUPRIORIDAD, "}\" style='cursor:pointer;' onclick =\"TablaJACH", "(this,2,'", NOFUNCION, "','", NOTABLA, "',1);\" >", TXTEXTO, " ", ICONOORDEN, "</th>"));
            //data - listarepresentante = '{ "CODOP" : @item.CODOP }'
            //return new HtmlString(string.Concat("<th style='cursor:pointer;' onclick=\"", NOFUNCION, "({propiedadordena:'", _TXCAMPO, "',direccionordena:'", _TXORDEN, "'});\" >", TXTEXTO, " ", ICONOORDEN, "</th>"));
        }
        //public static HtmlString onClickTableJACH()
        //{      
        //    return new HtmlString(string.Concat("onclick =\"TablaJACH(this,1,'", NOFUNCION, "','", NOTABLA, "',1);\""));
        //    //data - listarepresentante = '{ "CODOP" : @item.CODOP }'
        //    //return new HtmlString(string.Concat("<th style='cursor:pointer;' onclick=\"", NOFUNCION, "({propiedadordena:'", _TXCAMPO, "',direccionordena:'", _TXORDEN, "'});\" >", TXTEXTO, " ", ICONOORDEN, "</th>"));
        //}

        //onclick =\"TablaJACH(this,1,'", NOFUNCION, "','", IDTABLE, "',1);\"


        private static string _TableId = null;
        public static HtmlString TableId(string Id)
        {
            _TableId = Id;
            return new HtmlString(" id='" + _TableId + "' ");
        }

        private static string GetTableId
        {
            get
            {

                if (_TableId.NoNulo())
                {
                    return _TableId;
                }
                else
                {
                    return "Tbl" + DateTime.Now.ToString("yyyyMMddHHmmss");
                }
            }
        }

        public static HtmlString Paginador(TableParam prm = null)
        {
            //Contenedor = PaC + IdTable
            //Pagina activa = PagA + IdTable
            //PaginaNormal = PaN + IdTable

            //Pagina Primera = PaF + IdTable
            //Pagina Antes = PaP + IdTable

            //Pagina siguiente = PaN + IdTable
            //Pagina Ultima = PaL + IdTable


            if (prm == null) { prm = new TableParam(); }
            if (prm.Size == size.ninguno) { prm.Size = size.standart; }

            string IdContenedor = "PgC" + GetTableId;
            //string IdPaginaNormal = "PgN" + GetTableId; // + Numero de pagina
            string IdPaginaActiva = "PgA" + GetTableId;

            //string IdPaginaPrimera = "PgF" + GetTableId;
            //string IdPaginaAntes = "PgP" + GetTableId;
            //string IdPaginaSiguiente = "PgN" + GetTableId;
            //string IdPaginaUltima = "PgL" + GetTableId;

            string IdPaginaCSS = "pg" + GetTableId.Minuscula();

            string Size;
            if (prm.Size == size.small) { Size = "pagination-sm"; }
            if (prm.Size == size.large) { Size = "pagination-lg"; }

            System.Text.StringBuilder s = new System.Text.StringBuilder("");


            if (_QTREGISTRO == 0)
            {
                s.Append("<div class='d-flex justify-content-between align-items-center flex-wrap'>");
                s.Append("<div class='d-flex flex-wrap py-2 mr-3'>");
                s.Append("<span class='text-muted'>");
                s.Append("No se encontraron registros");
                s.Append("</span>");
                s.Append("</div>");
                s.Append("</div>");
                return new HtmlString(s.ToString());
            }

            if (FLSABANA == true || _QTPAGINAENCONTRADA == 0)
            {
                s.Append("<div class='d-flex justify-content-between align-items-center flex-wrap'>");
                s.Append("<div class='d-flex flex-wrap py-2 mr-3'>");
                s.Append("<span class='text-muted'>");
                s.Append(string.Concat("Se encontraron ", _QTREGISTRO, "registros"));
                s.Append("</span>");
                s.Append("</div>");
                s.Append("</div>");
                return new HtmlString(s.ToString());
            }
            else
            {
                //s.Append("<div class='kt-separator kt-separator--space-md kt-separator--border-dashed'></div>");

                s.Append("<div class='d-flex justify-content-between align-items-center flex-wrap'>");

                s.Append("<div id='" + IdContenedor + "' class='d-flex flex-wrap py-2 mr-3'>");

                int start = (_NUPAGINAACTUAL) - ((_NUPAGINAACTUAL) % _QTPAGINAPORDEFECTO);
                int end = (_NUPAGINAACTUAL) + (_QTPAGINAPORDEFECTO - ((_NUPAGINAACTUAL) % _QTPAGINAPORDEFECTO));


                if (_NUPAGINAACTUAL > 0)
                {
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 " + IdPaginaCSS + "' data-codigo ='{\"NuPagina\":0}' ><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>"));
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 " + IdPaginaCSS + "' data-codigo ='{\"NuPagina\":", _NUPAGINAACTUAL - 1, "}' ><i class='ki ki-bold-arrow-back icon-xs'></i></a>"));
                }
                else
                {
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled'><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>"));
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled'><i class='ki ki-bold-arrow-back icon-xs'></i></a>"));
                }

                if (_QTPAGINAENCONTRADA > _QTPAGINAPORDEFECTO)
                {
                    if (start > _QTPAGINAPORDEFECTO - 1)
                    {

                    }
                }

                for (int i = start; i <= end - 1; i++)
                {
                    if (i < _QTPAGINAENCONTRADA)
                    {
                        if (i == _NUPAGINAACTUAL)
                        {

                            s.Append(string.Concat("<a class='btn btn-icon btn-sm border-0 btn-light btn-hover-primary active mr-2 my-1' id='" + IdPaginaActiva + "' data-activepage='{\"NuPagina\":", i, "}' href='#' >" + (i + 1) + "</a>"));
                        }
                        else
                        {
                            s.Append(string.Concat("<a class='btn btn-icon btn-sm border-0 btn-light mr-2 my-1'  href='#' data-codigo='{\"NuPagina\":", i, "}' >" + (i + 1) + "</a>"));
                            //s.Append("<li><a href=""#"">" & i + 1 & "</a></li>")
                        }

                    }
                }

                if (_QTPAGINAENCONTRADA > end)
                {

                    //s.Append(string.Concat("<li class='page active page-item'><a class='page-link' id='paginaactiva' data-activepage =\"", i, "\"  href='#' >" + (i + 1) + "</a></li>"));
                    //s.Append(string.Concat("<li class='disabled PagedList-ellipses' ><a href='#' >..</a></li>"));

                    //s.Append("<li><a href=""#"">..</a></li>")
                    //Controls.Add(createButton("..", i))
                    //Dim lnk_final As LinkButton = createButton("Final", i + 1)
                    //'lnk_final.ValidationGroup = "Final"
                    //Controls.Add(lnk_final) 'PageCount - 1)) '"&gt;&gt;"

                    //s.Append("<li class=""PagedList-skipToLast""><a href=""#"">»»</a></li>")


                }


                if (_NUPAGINAACTUAL == (_QTPAGINAENCONTRADA - 1))
                {
                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled' href='#' data-codigo ='{\"NuPagina\":", _NUPAGINAACTUAL + 1, "}' ><i class='ki ki-bold-arrow-next icon-xs'></i></a>"));
                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled' href='#' data-codigo ='{\"NuPagina\":", _QTPAGINAENCONTRADA - 1, "}' ><i class='ki ki-bold-double-arrow-next icon-xs'></i></a>"));


                }
                else
                {

                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1' href='#'><i class='ki ki-bold-arrow-next icon-xs'></i></a>"));
                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1' href='#'><i class='ki ki-bold-double-arrow-next icon-xs'></i></a>"));


                }



                s.Append("</div>");


                s.Append("<div class='d-flex align-items-center py-3'>");
                s.Append("<select class='form-control form-control-sm font-weight-bold mr-4 border-0 bg-light' style='width: 60px'>");
                s.Append("<option value='10'>10</option>");
                s.Append("<option value='20'>20</option>");
                s.Append("<option value='30'>30</option>");
                s.Append("<option value='50'>50</option>");
                s.Append("<option value='100'>100</option>");
                s.Append("</select>");
                s.Append("<span class='text-muted'>");
                s.Append(string.Concat("Pág. ", _NUPAGINAACTUAL + 1, " de ", _QTPAGINAENCONTRADA, ", #total: ", _QTREGISTRO));
                s.Append("</span>");
                s.Append("</div>");
                s.Append("</div>");

            }

            //<div class="pagination-container"><ul class="pagination"><li class="PagedList-skipToFirst"><a href="/JNE.CAJA/Tramite/Index?page=1&amp;ID_PROCEDIMIENTO=1">««</a></li><li class="PagedList-skipToPrevious"><a href="/JNE.CAJA/Tramite/Index?page=6&amp;ID_PROCEDIMIENTO=1" rel="prev">«</a></li><li class="disabled PagedList-ellipses"><a>&#8230;</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=2&amp;ID_PROCEDIMIENTO=1">2</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=3&amp;ID_PROCEDIMIENTO=1">3</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=4&amp;ID_PROCEDIMIENTO=1">4</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=5&amp;ID_PROCEDIMIENTO=1">5</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=6&amp;ID_PROCEDIMIENTO=1">6</a></li><li class="active"><a>7</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=8&amp;ID_PROCEDIMIENTO=1">8</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=9&amp;ID_PROCEDIMIENTO=1">9</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=10&amp;ID_PROCEDIMIENTO=1">10</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=11&amp;ID_PROCEDIMIENTO=1">11</a></li><li class="disabled PagedList-ellipses"><a>&#8230;</a></li><li class="PagedList-skipToNext"><a href="/JNE.CAJA/Tramite/Index?page=8&amp;ID_PROCEDIMIENTO=1" rel="next">»</a></li><li class="PagedList-skipToLast"><a href="/JNE.CAJA/Tramite/Index?page=21&amp;ID_PROCEDIMIENTO=1">»»</a></li></ul></div>

            return new HtmlString(s.ToString());
        }

        public class TableParam
        {
            public size Size { get; set; }

            public TableParam()
            {
                Size = size.ninguno;
            }

        }

        public enum size
        {
            ninguno = 0,
            standart = 1,
            large = 2,
            small = 3
        }

    }


    [Serializable()]
    public class BeOrden
    {
        [JsonPropertyName("property")] public string property { get; set; }
        [JsonPropertyName("direction")] public string direction { get; set; }
        [JsonPropertyName("priority")] public int priority { get; set; }

        public string directionImage
        {
            get
            {
                if (direction == "ASC") { return "<span style='float:right;' class='glyphicon glyphicon-sort-by-attributes'></span>"; }
                else
                {
                    return "<span style='float:right;' class='glyphicon glyphicon-sort-by-attributes-alt'></span>";
                }

            }
        }

        ~BeOrden() { }
    }

}