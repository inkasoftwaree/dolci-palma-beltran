using Microsoft.AspNetCore.Html;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace Mozo.Comun.Helper.Global
{
    public static partial class Glo
    {
        public static bool FlPage { get; set; } = true;
        private static int? PageCount = null;
        private static int? PageSize = null;
        private static int? PageIndex = null;
        private static int? RowsCount = null;

        //private static bool FLSABANA = false;

        public static IEnumerable<t> Paging<t>(this IEnumerable<t> source, int? pageIndex, int? pageSize = 10)
        {
            FlPage = true;

            PageCount = -1;
            PageSize = -1;
            PageIndex = -1;
            RowsCount = 0;

            PageIndex = pageIndex;
            PageSize = pageSize;
            if (source.Count().Equals(0))
            {
                return source;
                //return source.Skip((_NUPAGINAACTUAL) * _QTREGISTROPORPAGINA).Take(_QTREGISTROPORPAGINA).ToList();
            }
            else
            {
                t Item = source.First();

                Type type = Item.GetType();
                PropertyInfo prop = type.GetProperty("RowsCount");

                if (prop != null)
                {
                    object Value = prop.GetValue(Item, null);
                    if (Value != null)
                    {
                        RowsCount = (int)Value;
                        PageCount = (int)Math.Ceiling((decimal)(RowsCount ?? default) / (PageSize ?? default));
                    }
                    else
                    {
                        RowsCount = source.Count();
                        FlPage = false;
                    }
                }


                return source;

            }
        }


        private static string pagerId = null;
        public static HtmlString PagerId(string Id)
        {
            pagerId = Id;
            return new HtmlString(" id='" + pagerId + "' ");
        }

        private static string GetPagerId
        {
            get
            {

                if (pagerId.NoNulo())
                {
                    return pagerId;
                }
                else
                {
                    return "Tbl" + DateTime.Now.ToString("yyyyMMddHHmmss");
                }
            }
        }

        public static HtmlString Pager()
        {            

            string IdContenedor = "PgC" + GetPagerId;
            string IdPaginaActiva = "PgA" + GetPagerId;

            string IdPaginaCSS = "pg" + GetPagerId.Minuscula();

            System.Text.StringBuilder s = new System.Text.StringBuilder("");


            if (RowsCount == 0)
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

            if (FlPage == false || PageCount == 0)
            {
                s.Append("<div class='d-flex justify-content-between align-items-center flex-wrap'>");
                s.Append("<div class='d-flex flex-wrap py-2 mr-3'>");
                s.Append("<span class='text-muted'>");
                s.Append(string.Concat("Se encontraron ", RowsCount, " registros"));
                s.Append("</span>");
                s.Append("</div>");
                s.Append("</div>");
                return new HtmlString(s.ToString());
            }
            else
            {
                // <div class="d-flex justify-content-between align-items-center flex-wrap">
                //	<div class="d-flex flex-wrap py-2 mr-3">
                //		<a href="#" class="btn btn-icon btn-sm btn-light mr-2 my-1">
                //			<i class="ki ki-bold-double-arrow-back icon-xs"></i>
                //		</a>
                //		<a href="#" class="btn btn-icon btn-sm btn-light mr-2 my-1">
                //			<i class="ki ki-bold-arrow-back icon-xs"></i>
                //		</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light mr-2 my-1">...</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light mr-2 my-1">23</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light btn-hover-primary active mr-2 my-1">24</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light mr-2 my-1">25</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light mr-2 my-1">26</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light mr-2 my-1">27</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light mr-2 my-1">28</a>
                //		<a href="#" class="btn btn-icon btn-sm border-0 btn-light mr-2 my-1">...</a>
                //		<a href="#" class="btn btn-icon btn-sm btn-light mr-2 my-1">
                //			<i class="ki ki-bold-arrow-next icon-xs"></i>
                //		</a>
                //		<a href="#" class="btn btn-icon btn-sm btn-light mr-2 my-1">
                //			<i class="ki ki-bold-double-arrow-next icon-xs"></i>
                //		</a>
                //	</div>
                //	<div class="d-flex align-items-center py-3">
                //		<div class="d-flex align-items-center">
                //			<div class="mr-2 text-muted">Loading...</div>
                //			<div class="spinner mr-10"></div>
                //		</div>
                //		<select class="form-control form-control-sm font-weight-bold mr-4 border-0 bg-light" style="width: 75px;">
                //			<option value="10">10</option>
                //			<option value="20">20</option>
                //			<option value="30">30</option>
                //			<option value="50">50</option>
                //			<option value="100">100</option>
                //		</select>
                //		<span class="text-muted">Displaying 10 of 230 records</span>
                //	</div>
                //</div>

                s.Append("<div class='d-flex justify-content-between align-items-center flex-wrap'>");

                s.Append("<div id='" + IdContenedor + "' class='d-flex flex-wrap py-2 mr-3'>");

                int? start = (PageIndex) - ((PageIndex) % PageCount);
                int? end = (PageIndex) + (PageCount - ((PageIndex) % PageCount));

                //int start = (_NuPaginaActual) - ((_NuPaginaActual) % _QtPaginaPorDefecto);
                //int end = (_NuPaginaActual) + (_QtPaginaPorDefecto - ((_NuPaginaActual) % _QtPaginaPorDefecto));

                if (PageIndex > 0)
                {
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1' data-codigo ='{\"PageIndex\":0}' ><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>"));
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1' data-codigo ='{\"PageIndex\":", PageIndex - 1, "}' ><i class='ki ki-bold-arrow-back icon-xs'></i></a>"));
                }
                else
                {
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled'><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>"));
                    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled'><i class='ki ki-bold-arrow-back icon-xs'></i></a>"));
                }
                //if (PageIndex > 0)
                //{
                //    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 " + IdPaginaCSS + "' data-codigo ='{\"PageIndex\":0}' ><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>"));
                //    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 " + IdPaginaCSS + "' data-codigo ='{\"PageIndex\":", PageIndex - 1, "}' ><i class='ki ki-bold-arrow-back icon-xs'></i></a>"));
                //}
                //else
                //{
                //    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled'><i class='ki ki-bold-double-arrow-back icon-xs'></i></a>"));
                //    s.Append(string.Concat("<a href='#' class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled'><i class='ki ki-bold-arrow-back icon-xs'></i></a>"));
                //}

                //if (_QTPAGINAENCONTRADA > _QTPAGINAPORDEFECTO)
                //{
                //    if (start > _QTPAGINAPORDEFECTO - 1)
                //    {

                //    }
                //}

                for (int i = start ?? default; i <= end - 1; i++)
                {
                    //if (i < _QTPAGINAENCONTRADA)
                    //{
                    if (i == PageIndex)
                    {

                        s.Append(string.Concat("<a class='btn btn-icon btn-sm border-0 btn-light btn-hover-primary active mr-2 my-1' id='" + IdPaginaActiva + "' data-activepage='{\"PageIndex\":", i, "}' href='#' >" + (i + 1) + "</a>"));
                    }
                    else
                    {
                        //btn btn-icon btn-sm border-0 btn-light mr-2 my-1
                        s.Append(string.Concat("<a class='btn btn-icon btn-sm border-0 btn-light mr-2 my-1' href='#' data-codigo='{\"PageIndex\":", i, "}' >" + (i + 1) + "</a>"));
                        //s.Append("<li><a href=""#"">" & i + 1 & "</a></li>")
                    }

                    //}
                }

                //if (_QTPAGINAENCONTRADA > end)
                //{

                //    //s.Append(string.Concat("<li class='page active page-item'><a class='page-link' id='paginaactiva' data-activepage =\"", i, "\"  href='#' >" + (i + 1) + "</a></li>"));
                //    //s.Append(string.Concat("<li class='disabled PagedList-ellipses' ><a href='#' >..</a></li>"));

                //    //s.Append("<li><a href=""#"">..</a></li>")
                //    //Controls.Add(createButton("..", i))
                //    //Dim lnk_final As LinkButton = createButton("Final", i + 1)
                //    //'lnk_final.ValidationGroup = "Final"
                //    //Controls.Add(lnk_final) 'PageCount - 1)) '"&gt;&gt;"

                //    //s.Append("<li class=""PagedList-skipToLast""><a href=""#"">»»</a></li>")


                //}


                if (PageIndex == (PageCount - 1))
                {

                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled' href='#'><i class='ki ki-bold-arrow-next icon-xs'></i></a>"));
                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1 disabled' href='#'><i class='ki ki-bold-double-arrow-next icon-xs'></i></a>"));
                }
                else
                {
                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1' href='#' data-codigo ='{\"PageIndex\":", PageIndex + 1, "}' ><i class='ki ki-bold-arrow-next icon-xs'></i></a>"));
                    s.Append(string.Concat("<a class='btn btn-icon btn-sm btn-light mr-2 my-1' href='#' data-codigo ='{\"PageIndex\":", PageCount - 1, "}' ><i class='ki ki-bold-double-arrow-next icon-xs'></i></a>"));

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
                s.Append(string.Concat("Pág. ", PageIndex + 1, " de ", PageCount, ", #total: ", RowsCount));
                s.Append("</span>");
                s.Append("</div>");
                s.Append("</div>");

            }

            //<div class="pagination-container"><ul class="pagination"><li class="PagedList-skipToFirst"><a href="/JNE.CAJA/Tramite/Index?page=1&amp;ID_PROCEDIMIENTO=1">««</a></li><li class="PagedList-skipToPrevious"><a href="/JNE.CAJA/Tramite/Index?page=6&amp;ID_PROCEDIMIENTO=1" rel="prev">«</a></li><li class="disabled PagedList-ellipses"><a>&#8230;</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=2&amp;ID_PROCEDIMIENTO=1">2</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=3&amp;ID_PROCEDIMIENTO=1">3</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=4&amp;ID_PROCEDIMIENTO=1">4</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=5&amp;ID_PROCEDIMIENTO=1">5</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=6&amp;ID_PROCEDIMIENTO=1">6</a></li><li class="active"><a>7</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=8&amp;ID_PROCEDIMIENTO=1">8</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=9&amp;ID_PROCEDIMIENTO=1">9</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=10&amp;ID_PROCEDIMIENTO=1">10</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=11&amp;ID_PROCEDIMIENTO=1">11</a></li><li class="disabled PagedList-ellipses"><a>&#8230;</a></li><li class="PagedList-skipToNext"><a href="/JNE.CAJA/Tramite/Index?page=8&amp;ID_PROCEDIMIENTO=1" rel="next">»</a></li><li class="PagedList-skipToLast"><a href="/JNE.CAJA/Tramite/Index?page=21&amp;ID_PROCEDIMIENTO=1">»»</a></li></ul></div>

            return new HtmlString(s.ToString());
        }

       

    }



}