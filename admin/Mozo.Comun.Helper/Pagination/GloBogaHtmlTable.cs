using Microsoft.AspNetCore.Html;
using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Mozo.Comun.Helper.Pagination
{
    public static partial class BogaPagin
    {
        public static bool FlPage { get; set; } = true;
        private static int? PageCount = null;
        private static int? PageSize = null;
        private static int? PageIndex = null;
        private static int? RowsCount = null;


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
                s.Append("<div class='row'>");
                s.Append("<div class='col-md-12'>");
                s.Append("No se encontraron registros");
                s.Append("</div>");
                s.Append("</div>");
                return new HtmlString(s.ToString());
            }

            if (FlPage == false || PageCount == 0)
            {
                s.Append("<div class='row'>");
                s.Append("<div class='col-md-12'>");
                s.Append(string.Concat("Se encontraron ", RowsCount, "registros"));
                s.Append("</div>");
                s.Append("</div>");
                return new HtmlString(s.ToString());
            }
            else
            {
                //s.Append("<div class='kt-separator kt-separator--space-md kt-separator--border-dashed'></div>");

                s.Append("<div class='row'>");
                s.Append("<div class='col-md-12'>");
                s.Append("<ul id='" + IdContenedor + "' class='mcgill-pagination-wrap text-center'>");


                int? start = (PageIndex) - ((PageIndex) % PageCount);
                int? end = (PageIndex) + (PageCount - ((PageIndex) % PageCount));




                if (PageIndex > 0)
                {
                    //s.Append(string.Concat("<li><a href='#' data-codigo ='{\"NuPageIndex\":0}' ><i class='fa fa-angle-left'></i></a></li>"));
                    s.Append(string.Concat("<li title='Anterior'><a href='#' data-codigo ='{\"NuPageIndex\":", PageIndex - 1, "}' ><i class='fa fa-angle-left'></i></a></li>"));
                }
                else
                {
                    //s.Append(string.Concat("<li class='kt-pagination__link--first' title='Inicio' ><a href='#'><i class='fa fa-angle-double-left kt-font-info'></i></a></li>"));
                    s.Append(string.Concat("<li title='Anterior' ><a href='#'><i class='fa fa-angle-left'></i></a></li>"));
                }

                //if (_QtPaginaEncontrada > _QtPaginaPorDefecto)
                //{
                //    if (start > _QtPaginaPorDefecto - 1)
                //    {

                //    }
                //}

                for (int i = start ?? default; i <= end - 1; i++)
                {
                    //if (i < _QtPaginaEncontrada)
                    //{
                        if (i == PageIndex)
                        {

                            s.Append(string.Concat("<li><a class='active' id='" + IdPaginaActiva + "' data-activepage='{\"NuPageIndex\":", i, "}' href='#' >" + (i + 1) + "</a></li>"));
                        }
                        else
                        {
                            s.Append(string.Concat("<li><a href='#' data-codigo='{\"NuPageIndex\":", i, "}' >" + (i + 1) + "</a></li>"));
                            //s.Append("<li><a href=""#"">" & i + 1 & "</a></li>")
                        }

                    //}
                }

                //if (_QtPaginaEncontrada > end)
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

                    s.Append(string.Concat("<li title='Siguiente' ><a href='#'><i class='fa fa-angle-right'></i></a></li>"));
                    //s.Append(string.Concat("<li class='kt-pagination__link--last kt-nav__item--disabled ' title='Final' ><a href='#'><i class='fa fa-angle-double-right kt-font-info'></i></a></li>"));

                }
                else
                {
                    s.Append(string.Concat("<li title='Siguiente' ><a href='#' data-codigo ='{\"NuPageIndex\":", PageIndex + 1, "}' ><i class='fa fa-angle-right'></i></a></li>"));
                    //s.Append(string.Concat("<li class='kt-pagination__link--last' title='Final' ><a href='#' data-codigo ='{\"NuPagina\":", _QtPaginaEncontrada - 1, "}' ><i class='fa fa-angle-double-right kt-font-info'></i></a></li>"));
                }

                //  <div class='row'>
                //           <div class='col-md-12'>
                //               <!-- Pagination -->
                //               <ul class='mcgill-pagination-wrap text-center'>
                //                   <li><a href="blog.html#"><i class='fa fa-angle-left'></i></a></li>
                //                   <li><a href="blog.html#">1</a></li>
                //                   <li><a href="blog.html#" class='active'>2</a></li>
                //                   <li><a href="blog.html#">3</a></li>
                //                   <li><a href="blog.html#"><i class='fa fa-angle-right'></i></a></li>
                //               </ul>
                //           </div>
                //       </div>

                s.Append("</ul>");

                s.Append("</div>");
                s.Append("</div>");

            }

            //<div class="pagination-container"><ul class="pagination"><li class="PagedList-skipToFirst"><a href="/JNE.CAJA/Tramite/Index?page=1&amp;ID_PROCEDIMIENTO=1">««</a></li><li class="PagedList-skipToPrevious"><a href="/JNE.CAJA/Tramite/Index?page=6&amp;ID_PROCEDIMIENTO=1" rel="prev">«</a></li><li class="disabled PagedList-ellipses"><a>&#8230;</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=2&amp;ID_PROCEDIMIENTO=1">2</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=3&amp;ID_PROCEDIMIENTO=1">3</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=4&amp;ID_PROCEDIMIENTO=1">4</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=5&amp;ID_PROCEDIMIENTO=1">5</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=6&amp;ID_PROCEDIMIENTO=1">6</a></li><li class="active"><a>7</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=8&amp;ID_PROCEDIMIENTO=1">8</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=9&amp;ID_PROCEDIMIENTO=1">9</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=10&amp;ID_PROCEDIMIENTO=1">10</a></li><li><a href="/JNE.CAJA/Tramite/Index?page=11&amp;ID_PROCEDIMIENTO=1">11</a></li><li class="disabled PagedList-ellipses"><a>&#8230;</a></li><li class="PagedList-skipToNext"><a href="/JNE.CAJA/Tramite/Index?page=8&amp;ID_PROCEDIMIENTO=1" rel="next">»</a></li><li class="PagedList-skipToLast"><a href="/JNE.CAJA/Tramite/Index?page=21&amp;ID_PROCEDIMIENTO=1">»»</a></li></ul></div>

            return new HtmlString(s.ToString());
        }



    }




}