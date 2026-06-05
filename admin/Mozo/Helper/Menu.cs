using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Routing;
using Mozo.Areas.Seguridad.Controllers;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class Menu
{
    public static HtmlString GetIcono(this int? CoTipoPagina)
    {

        if (CoTipoPagina == 1 || CoTipoPagina == 2)
        {
            return new HtmlString("fl flaticon-menu-2");

        }
        else if (CoTipoPagina == 3)
        {
            return new HtmlString("fa fa-external-link-alt");
        }
        else if (CoTipoPagina == 4)
        {
            return new HtmlString("fa fa-cloud");
        }
        else
        {
            return new HtmlString("");
        }

    }
    public static HtmlString GetText(this int? CoTipoPagina, string NoOpcion, string NoArea, string NoControlador, string NoAccion)
    {

        if (CoTipoPagina == 1 || CoTipoPagina == 2)
        {
            return new HtmlString(NoOpcion);

        }
        else if (CoTipoPagina == 3)
        {
            return new HtmlString(string.Concat(NoArea, " / ", NoControlador, "/", NoAccion));
        }
        else if (CoTipoPagina == 4)
        {
            return new HtmlString(string.Concat(NoArea, " / ", NoControlador, "/", NoAccion));
        }
        else
        {
            return new HtmlString("");
        }

    }
    public static IHtmlContent Cargar(this string url, ViewContext c)
    {
        RouteValueDictionary rv = c.RouteData.Values;
        object NoArea;
        object NoControlador;
        object NoAccion;

        //string page = $"{rv["page"]}".ToLowerInvariant();

        rv.TryGetValue("area", out NoArea);
        rv.TryGetValue("controller", out NoControlador);
        rv.TryGetValue("action", out NoAccion);


        //string Area = c.RouteData.DataTokens["area"].Text();// .Values.Values.TryGetValue("area", Area);
        //string Controller = c.RouteData.DataTokens["Controller"].Text();//c.Request.RequestContext.RouteData.Values["Controller"].Text();
        //string Action = c.RouteData.DataTokens["Action"].Text(); // c.Request.RequestContext.RouteData.Values["Action"].Text();

        //GlobalMenuModel Menu = new GlobalMenuModel();
        //Menu.ModuloUsuarioCol = HelperMenu.GetAllModulo(Sesion, _moduloUsuarioService, _menuService, _paginaService);


        GlobalMenuModel SessionMenu = Yo.GetMenu();
        //if (SessionMenu == null)
        //{
        //    SessionMenu = new GlobalMenuModel();
        //    Menu.ModuloUsuarioCol = HelperMenu.GetAllModulo(Sesion, _moduloUsuarioService, _menuService, _paginaService);
        //}

        PaginaModel PaginaSeleccionada = null;
        SubPaginaModel SubPaginaSeleccionada = null;

        //PaginaSeleccionada.NoArea = NoArea.Text();
        //PaginaSeleccionada.NoControlador = NoControlador.Text();
        //PaginaSeleccionada.NoAccion = NoAccion.Text();


        //IEnumerable<ModuloUsuarioModel> ss = r.AsNotNull();
        foreach (ModuloUsuarioModel ModuloUsuario in SessionMenu.ModuloUsuarioCol)
        {
            if (PaginaSeleccionada != null || SubPaginaSeleccionada != null)
            {
                break;
            }
            foreach (MenuModel Menu in ModuloUsuario.MenuCol.AsNotNull())
            {
                PaginaSeleccionada = Menu.PaginalCol.FirstOrDefault(x => x.NoArea == NoArea.Text() && x.NoControlador == NoControlador.Text() && (x.NoAccion == NoAccion.Text() || x.NoParametro == "*"));
                if (PaginaSeleccionada == null)
                {
                    foreach (PaginaModel Pagina in Menu.PaginalCol.AsNotNull())
                    {
                        if (Pagina.SubPaginaCol != null)
                        {
                            SubPaginaSeleccionada = Pagina.SubPaginaCol.FirstOrDefault(x => x.NoArea == NoArea.Text() && x.NoControlador == NoControlador.Text() && (x.NoAccion == NoAccion.Text() || x.NoParametro == "*"));
                            if (SubPaginaSeleccionada != null)
                            {
                                break;
                            }

                        }
                    }
                }
                else
                {
                    break;
                }
            }
        }

        Yo.SetPaginaActual(PaginaSeleccionada, SubPaginaSeleccionada);

        if (PaginaSeleccionada == null)
        {
            PaginaSeleccionada = SessionMenu.PaginaSeleccionada;
        }
        if (SubPaginaSeleccionada == null)
        {
            SubPaginaSeleccionada = SessionMenu.SubPaginaSeleccionada;
        }
        //PaginaModel i =  r.Find(x => x.NoArea.Mayuscula() == Area & x.NoControlador.Mayuscula() == controller & x.NoAccion.Mayuscula() == Action );
        return Generar(SessionMenu.ModuloUsuarioCol, url, PaginaSeleccionada, SubPaginaSeleccionada);
    }


    private static IHtmlContent Generar(this IEnumerable<ModuloUsuarioModel> r, string url, PaginaModel PaginaSeleccionada, SubPaginaModel SubPaginaSeleccionada)
    {
        StringBuilder s = new StringBuilder("");
        s.Append("<li class='menu-item' aria-haspopup='true'>");
        s.Append(string.Concat("<a href='", string.Format(url, "Home/Index"), "' class='menu-link'>"));
        s.Append("<span class='svg-icon menu-icon'>");

        s.Append("<svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'>");
        s.Append("<g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'>");
        s.Append("<polygon points='0 0 24 0 24 24 0 24' />");
        s.Append("<path d='M12.9336061,16.072447 L19.36,10.9564761 L19.5181585,10.8312381 C20.1676248,10.3169571 20.2772143,9.3735535 19.7629333,8.72408713 C19.6917232,8.63415859 19.6104327,8.55269514 19.5206557,8.48129411 L12.9336854,3.24257445 C12.3871201,2.80788259 11.6128799,2.80788259 11.0663146,3.24257445 L4.47482784,8.48488609 C3.82645598,9.00054628 3.71887192,9.94418071 4.23453211,10.5925526 C4.30500305,10.6811601 4.38527899,10.7615046 4.47382636,10.8320511 L4.63,10.9564761 L11.0659024,16.0730648 C11.6126744,16.5077525 12.3871218,16.5074963 12.9336061,16.072447 Z' fill='#000000' fill-rule='nonzero' />");
        s.Append("<path d='M11.0563554,18.6706981 L5.33593024,14.122919 C4.94553994,13.8125559 4.37746707,13.8774308 4.06710397,14.2678211 C4.06471678,14.2708238 4.06234874,14.2738418 4.06,14.2768747 L4.06,14.2768747 C3.75257288,14.6738539 3.82516916,15.244888 4.22214834,15.5523151 C4.22358765,15.5534297 4.2250303,15.55454 4.22647627,15.555646 L11.0872776,20.8031356 C11.6250734,21.2144692 12.371757,21.2145375 12.909628,20.8033023 L19.7677785,15.559828 C20.1693192,15.2528257 20.2459576,14.6784381 19.9389553,14.2768974 C19.9376429,14.2751809 19.9363245,14.2734691 19.935,14.2717619 L19.935,14.2717619 C19.6266937,13.8743807 19.0546209,13.8021712 18.6572397,14.1104775 C18.654352,14.112718 18.6514778,14.1149757 18.6486172,14.1172508 L12.9235044,18.6705218 C12.377022,19.1051477 11.6029199,19.1052208 11.0563554,18.6706981 Z' fill='#000000' opacity='0.3' />");
        s.Append("</g>");
        s.Append("</svg>");

        s.Append("</span>");
        s.Append("<span class='menu-text'>Dashboard</span>");
        s.Append("</a>");
        s.Append("</li>");

        foreach (ModuloUsuarioModel Modulo in r.AsNotNull())
        {
            s.Append("<li class='menu-section'>");
            //s.Append("<i class='" + Modulo.NoIcono + " text-white mr-2'></i>");
            s.Append(string.Concat("<h4 class='menu-text' title='", Modulo.NoModuloDescripcion, "'><i class='" + Modulo.NoIcono + " text-hover-white mr-2'></i>", Modulo.NoModulo, "</h4>"));
            s.Append("<i class='menu-icon ki ki-bold-more-hor icon-md'></i>");
            s.Append("</li>");

            foreach (MenuModel Menu in Modulo.MenuCol.AsNotNull())
            {
                string ClassMenu = null;

                if (PaginaSeleccionada != null)
                {
                    //PaginaModel Ptmp = Menu.PaginalCol.FirstOrDefault(x => x.NoArea == PaginaSeleccionada.NoArea && x.NoControlador == PaginaSeleccionada.NoControlador && x.NoAccion == PaginaSeleccionada.NoAccion);
                    PaginaModel Ptmp = Menu.PaginalCol.FirstOrDefault(x => x.CoPagina == PaginaSeleccionada.CoPagina);
                    if (Ptmp != null)
                    {
                        ClassMenu = " menu-item-here menu-item-open";
                    }
                }
                if (SubPaginaSeleccionada != null)
                {
                    //PaginaModel Ptmp = Menu.PaginalCol.FirstOrDefault(x => x.NoArea == PaginaSeleccionada.NoArea && x.NoControlador == PaginaSeleccionada.NoControlador && x.NoAccion == PaginaSeleccionada.NoAccion);
                    PaginaModel Ptmp = Menu.PaginalCol.FirstOrDefault(x => x.CoPagina == SubPaginaSeleccionada.CoPaginaPadre);
                    if (Ptmp != null)
                    {
                        ClassMenu = " menu-item-here menu-item-open";
                    }
                }



                s.Append("<li class='menu-item menu-item-submenu" + ClassMenu + "' aria-haspopup='true' data-menu-toggle='hover'>");
                s.Append("<a href='javascript:;' class='menu-link menu-toggle'>");



                s.Append("<span class='svg-icon menu-icon'>");
                s.Append("<svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1'>");
                s.Append("<g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'>");
                s.Append("<rect x='0' y='0' width='24' height='24' />");
                s.Append("<rect fill='#000000' x='4' y='4' width='7' height='7' rx='1.5' />");
                s.Append("<path d='M5.5,13 L9.5,13 C10.3284271,13 11,13.6715729 11,14.5 L11,18.5 C11,19.3284271 10.3284271,20 9.5,20 L5.5,20 C4.67157288,20 4,19.3284271 4,18.5 L4,14.5 C4,13.6715729 4.67157288,13 5.5,13 Z M14.5,4 L18.5,4 C19.3284271,4 20,4.67157288 20,5.5 L20,9.5 C20,10.3284271 19.3284271,11 18.5,11 L14.5,11 C13.6715729,11 13,10.3284271 13,9.5 L13,5.5 C13,4.67157288 13.6715729,4 14.5,4 Z M14.5,13 L18.5,13 C19.3284271,13 20,13.6715729 20,14.5 L20,18.5 C20,19.3284271 19.3284271,20 18.5,20 L14.5,20 C13.6715729,20 13,19.3284271 13,18.5 L13,14.5 C13,13.6715729 13.6715729,13 14.5,13 Z' fill='#000000' opacity='0.3' />");
                s.Append("</g>");
                s.Append("</svg>");
                s.Append("</span>");

                s.Append("<span class='menu-text'>" + Menu.NoMenu + "</span>");
                s.Append("<i class='menu-arrow'></i>");
                s.Append("</a>");

                //s.Append(string.Concat("<a href='#' ><i class='fa fa-angle-double-right'></i><span class='menu-title' >", Menu.NoMenu, "</span></a>"));
                s.Append("<div class='menu-submenu'>");
                s.Append("<i class='menu-arrow'></i>");
                s.Append("<ul class='menu-subnav'>");

                s.Append("<li class='menu-item menu-item-parent' aria-haspopup='true'>");
                s.Append("<span class='menu-link'>");
                s.Append("<span class='menu-text'>" + Menu.NoMenu + "</span>");
                s.Append("</span>");
                s.Append("</li>");

                foreach (PaginaModel Pagina in Menu.PaginalCol.AsNotNull())
                {


                    int QtSubPagina = Pagina.SubPaginaCol.AsNotNull().Count();
                    if (QtSubPagina == 0)
                    {
                        string ClassPaginaSola = "";
                        if (PaginaSeleccionada != null)
                        {
                            //if (Pagina.NoArea == PaginaSeleccionada.NoArea && Pagina.NoControlador == PaginaSeleccionada.NoControlador && Pagina.NoAccion == PaginaSeleccionada.NoAccion)
                            if (Pagina.CoPagina == PaginaSeleccionada.CoPagina)
                            {
                                ClassPaginaSola = " menu-item-active";
                            }
                        }
                        s.Append("<li aria-haspopup='true' class='menu-item " + ClassPaginaSola + (Pagina.TxDescripcion.NoNulo() ? string.Concat("' title='", Pagina.TxDescripcion, "' ") : "") + "' >");
                        s.Append("<a class='menu-link' href='" + (Pagina.NoControlador.EsNulo() ? "#" : string.Format(url, string.Concat(Pagina.NoArea, "/", Pagina.NoControlador, "/", Pagina.NoAccion))) + "' >");
                        s.Append("<i class='menu-bullet menu-bullet-dot'><span></span>");
                        s.Append("</i>");
                        s.Append("<span class='menu-text'>" + Pagina.NoOpcion + "</span>");
                        s.Append("</a>");
                        s.Append("</li>");

                    }
                    else
                    {
                        string ClassSubMenuAbierto = "";
                        if (SubPaginaSeleccionada != null)
                        {
                            ClassSubMenuAbierto = "menu-item-open";
                        }
                        // <li class='kt-menu__item kt-menu__item--submenu' aria-haspopup='true' data-ktmenu-submenu-toggle='hover'><a href='javascript:;' class='kt-menu__link kt-menu__toggle'><i class='kt-menu__link-bullet kt-menu__link-bullet--dot'><span></span></i><span class='kt-menu__link-text'>Advanced</span><i class='kt-menu__ver-arrow la la-angle-right'></i></a>


                        s.Append("<li class='menu-item menu-item-submenu " + ClassSubMenuAbierto + "' aria-haspopup='true' data-menu-toggle='hover'>");
                        s.Append("<a href='javascript:;' class='menu-link menu-toggle'>");
                        s.Append("<i class='menu-bullet menu-bullet-line'><span></span></i>");
                        s.Append("<span class='menu-text'>" + Pagina.NoOpcion + "</span>");
                        s.Append("<i class='menu-arrow'></i>");
                        s.Append("</a>");

                        s.Append("<div class='menu-submenu'>");
                        s.Append("<i class='menu-arrow'></i>");
                        s.Append("<ul class='menu-subnav'>");
                        foreach (SubPaginaModel SubPagina in Pagina.SubPaginaCol.AsNotNull())
                        {
                            string ClassSubMenuSeleccionado = "";
                            if (SubPaginaSeleccionada != null)
                            {
                                // if (SubPagina.NoArea == SubPaginaSeleccionada.NoArea && SubPagina.NoControlador == SubPaginaSeleccionada.NoControlador && SubPagina.NoAccion == SubPaginaSeleccionada.NoAccion)
                                if (SubPagina.CoPagina == SubPaginaSeleccionada.CoPagina)
                                {
                                    ClassSubMenuSeleccionado = "menu-item-active";
                                }
                            }
                            s.Append("<li class='menu-item " + ClassSubMenuSeleccionado + "' " + (SubPagina.TxDescripcion.NoNulo() ? string.Concat("' title='", SubPagina.TxDescripcion, "' ") : "") + " aria-haspopup='true'>");
                            s.Append("<a href='" + (SubPagina.NoControlador.EsNulo() ? "#" : string.Format(url, string.Concat(SubPagina.NoArea, "/", SubPagina.NoControlador, "/", SubPagina.NoAccion))) + "' class='menu-link'>");
                            s.Append("<i class='menu-bullet menu-bullet-dot'><span></span></i>");
                            s.Append("<span class='menu-text'>" + SubPagina.NoOpcion + "</span>");
                            s.Append("</a>");
                            s.Append("</li>");

                        }




                        //foreach (SubPaginaModel SubPagina in Pagina.SubPaginaCol.AsNotNull())
                        //{
                        //    string ClassPaginaSola = "is-shown";
                        //    if (SubPaginaSeleccionada != null)
                        //    {
                        //        if (SubPagina.NoArea == SubPaginaSeleccionada.NoArea && SubPagina.NoControlador == SubPaginaSeleccionada.NoControlador && SubPagina.NoAccion == SubPaginaSeleccionada.NoAccion)
                        //        {
                        //            ClassPaginaSola = "active";
                        //        }
                        //    }
                        //    s.Append(string.Concat("<li class='", ClassPaginaSola, (SubPagina.TxDescripcion.NoNulo() ? string.Concat("' title='", SubPagina.TxDescripcion, "' ") : ""), "'><a class='menu-item' href='", (SubPagina.NoControlador.EsNulo() ? "#" : string.Format(url, string.Concat(SubPagina.NoArea, "/", SubPagina.NoControlador, "/", SubPagina.NoAccion))), "' >", SubPagina.NoOpcion, "</a></li>"));

                        //}
                        s.Append("</ul>");
                        s.Append("</div>");
                        s.Append("</li>");

                    }
                }

                s.Append("</ul>");
                s.Append("</div>");
                s.Append("</li>");

            }


        }




        //var newList = _origen.GroupBy(x => new { x.CoArea, x.NoArea })
        //             .Select(y => new PaginaModel()
        //             {
        //                 CoArea = y.Key.CoArea,
        //                 NoArea = y.Key.NoArea,
        //                 children = y.ToList()
        //             }
        //             );

        //foreach (var i in newList)
        //{
        //    //s.Append("<li class='navigation-header open'>");
        //    //s.Append(string.Concat("<span>", i.NoArea, "</span><i data-toggle='tooltip' data-placement='right' data-original-title='", i.NoArea, "' class='ft-more-horizontal ft-minus'></i>"));
        //    //s.Append("</li>");

        //    _origenChildren = i.children;
        //    Carguito(i, url,true, PaginaSeleccionada);
        //}


        return new HtmlString(s.ToString());
    }

}