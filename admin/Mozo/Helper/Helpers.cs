using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Mozo
{
    public class Button
    {
        // 0 = CssStandart
        // 1 = CssSmall
        // 2 = CssIcon
        // 3 = Value Button
        // 4 = Tooltip Button
        // 5 = Icono
        // 6 = Color icono



        private static readonly Dictionary<int, List<string>> PropertyButton
                                = new Dictionary<int, List<string>> {

                                   { EnuCommon.CoTipoBoton.Nuevo, new List<string>(){ "btn btn-secondary btn-hover-brand", null, "btn btn-secondary btn-hover-brand btn-sm btn-icon", "Nuevo", "Nuevo registro","la la-plus-circle",null } },
                                   { EnuCommon.CoTipoBoton.Graba, new List<string>() { "btn btn-primary",null, "btn btn-primary btn-sm btn-icon", "Grabar", "Grabar registro","la la-save", null  }},
                                   { EnuCommon.CoTipoBoton.Elimina, new List<string>() { "btn btn-danger", null,"btn btn-danger btn-sm btn-icon",  "Eliminar", "Eliminar registro","la la-trash", "text-danger" }},
                                   { EnuCommon.CoTipoBoton.Busca, new List<string>() { "btn btn-info",  null,"btn btn-info btn-sm btn-icon",  "Buscar", "Buscar registro(s)","la la-search", null }},
                                   { EnuCommon.CoTipoBoton.Reporte, new List<string>() { "btn btn-outline-info", null,"btn btn-outline-info btn-sm btn-icon",  "Reporte", "Reporte","la la-print", null }},
                                   { EnuCommon.CoTipoBoton.Salir, new List<string>() { "btn btn-warning", null,"btn btn-warning btn-sm btn-icon",  "Salir", "Salir", "la la-close", null }},
                                   { EnuCommon.CoTipoBoton.Refresca, new List<string>() { "btn btn-outline-primary", null,"btn btn-outline-primary btn-sm btn-icon",  "Actualizar", "Actualizar información", "la la-refresh", null }},
                                   { EnuCommon.CoTipoBoton.Ejecuta,new List<string>() { "btn btn-outline-secondary", null,"btn btn-outline-secondary btn-sm btn-icon",  "Ejecutar", "Ejecutar", "fa fa-running", null }},
                                   { EnuCommon.CoTipoBoton.Edita, new List<string>(){ "btn btn-outline-primary", null,"btn btn-outline-primary btn-sm btn-icon",  "Editar", "Editar registro", "la la-edit", null }},
                                   { EnuCommon.CoTipoBoton.Adjunto, new List<string>(){ "btn btn-outline-brand", null,"btn btn-outline-brand btn-sm btn-icon", "Adjuntar", "Adjuntar archivo", "fa fa-paperclip", null }},
                                   { EnuCommon.CoTipoBoton.Traspaso, new List<string>() { "btn btn-brand", null,"btn btn-brand btn-sm btn-icon",   "Traspasar", "Traspasar","la la-reply-all", null }},
                                   { EnuCommon.CoTipoBoton.Seleccion, new List<string>() { "btn btn-outline-success", null,"btn btn-outline-success btn-sm btn-icon",  "Seleccionar", "Selecionar registro", "fa fa-hand-pointer",null }},

                                   { EnuCommon.CoTipoBoton.Mas, new List<string>() { "btn btn-secondary btn-hover-brand", null,"btn btn-secondary btn-hover-brand btn-sm btn-icon", "Aumentar", "Aumentar", "la la-plus-circle", null }},
                                   { EnuCommon.CoTipoBoton.Menos, new List<string>() { "btn btn-danger", null,"btn btn-danger btn-sm btn-icon",   "Disminuir", "Disminuir", "la la-minus-circle", null }},

                                   // <a href="custom/apps/user/add-user.html" class="btn btn-label-brand btn-bold">                                
                                 
    

                                   //btn btn-icon btn-primary btn-sm mr-1
                                 
                              

                                   { EnuCommon.CoTipoBoton.NuevoCabecera, new List<string>() { "btn btn-light-primary font-weight-bold ml-2", null, null,  "Nuevo", "Nuevo registro", null, null }},

                                   { EnuCommon.CoTipoBoton.Check, new List<string>() {null,null,null,null,null}}, //Solo para indicar q es de tipo check, donde cambia de estado a Activo E Inactivo
                                   { EnuCommon.CoTipoBoton.Separator, new List<string>() {null,null,null,null,null}}, //Solo para indicar q es de tipo check, donde cambia de estado a Activo E Inactivo
                                      //                                                                                        0 = CssStandart
                                                                                                                            // 1 = CssSmall
                                                                                                                            // 2 = CssIcon
                                                                                                                            // 3 = Value Button
                                                                                                                            // 4 = Tooltip Button
                                                                                                                            // 5 = Icono
                                                                                                                            // 6 = Color icono
                                   
                                   //*Solo Icono*//
                                   { EnuCommon.CoTipoBoton.Activo, new List<string>() {  null,"btn btn-outline-success btn-hover-success btn-sm btn-icon", null,  "Activo", "Activo", "la la-check", "text-success" }},
                                    { EnuCommon.CoTipoBoton.Inactivo, new List<string>() {  null,"btn btn-outline-danger btn-hover-danger btn-sm btn-icon", null, "Inactivo", "Inactivo","la la-close", "text-danger" }},
                                    //*Fin Solo Icono*//

                                  { EnuCommon.CoTipoBoton.LinkBlank, new List<string>() {  null, null, null, null, null, null, "la la-external-link", "text-warning" }},
                                     { EnuCommon.CoTipoBoton.LinkSelf, new List<string>() {  null, null, null, null, null, null, "la la-link", "text-warning"  }},
                                             { EnuCommon.CoTipoBoton.Question, new List<string>() {  null, null, null, null, null, null, "la la-question", "text-warning"  }}, 
                                     //{ EnuCommon.CoTipoBoton.Link, new List<string>() { "btn btn-outline-info", null,"btn btn-outline-info btn-sm btn-icon",  "Reporte", "Reporte" }},

                                };

        // Leyenda 
        // {0} = TxUrl
        // {1} = TxTarget
        // {2} = TxDataCodigo
        // {3} = TxIconoColor
        // {4} = TxIcono
        // {5} = TxValue
        // {6} = TxTooltip
        // {7} = TxCommand




        private string _TxUrl;
        public string TxUrl
        {
            get
            {
                if (_TxUrl.EsNulo())
                {
                    return "#";
                }
                else
                {
                    return _TxUrl;
                }
            }
            set
            {
                _TxUrl = value;
            }
        }


        public string TxTarget { get; set; }
        public string TxCommand { get; set; }
        public string TxDataCodigo { get; set; }
        public int? Link { get; set; }



        public int CoTipoBoton { get; set; }
        public object HtmlAttributes { get; set; }
        public object CustomAtributes { get; set; }
        public int CoSize { get; set; } = EnuCommon.Size.Standart;

        public string TxCss
        {
            get
            {
                if (CoSize == EnuCommon.Size.Standart)
                {
                    return PropertyButton[CoTipoBoton][0];
                }
                else if (CoSize == EnuCommon.Size.Small)
                {
                    return PropertyButton[CoTipoBoton][1];
                }
                else if (CoSize == EnuCommon.Size.Icon)
                {
                    return PropertyButton[CoTipoBoton][2];
                }
                else
                {
                    return null;
                }
            }
        }




        //public Icon Icon
        //{
        //    get
        //    {
        //        return new Icon() { CoTipoBoton = CoTipoBoton };
        //    }
        //}

        private string _TxValue;
        public string TxValue
        {
            get
            {
                if (_TxValue.EsNulo())
                {
                    return PropertyButton[CoTipoBoton][3];
                }
                else
                {
                    return _TxValue;
                }
            }
            set
            {
                _TxValue = value;
            }
        }



        private string _TxTooltip;
        public string TxTooltip
        {
            get
            {
                if (_TxTooltip.EsNulo())
                {
                    return PropertyButton[CoTipoBoton][4];
                }
                else
                {
                    return _TxTooltip;
                }
            }
            set
            {
                _TxTooltip = value;
            }
        }



        private string _TxIcono;
        public string TxIcono
        {
            get
            {
                if (_TxIcono.EsNulo())
                {
                    return PropertyButton[CoTipoBoton][5];
                }
                else
                {
                    return _TxIcono;
                }
            }
            set
            {
                _TxIcono = value;
            }
        }



        private string _TxIconoColor;
        public string TxIconoColor
        {
            get
            {
                if (_TxIconoColor.EsNulo())
                {
                    return PropertyButton[CoTipoBoton][6];
                }
                else
                {
                    return _TxIconoColor;
                }
            }
            set
            {
                _TxIconoColor = value;
            }
        }




    }

    public static partial class Html2
    {
        // <i class="kt-nav__link-icon @(Item.CoEstReg == 1 ? "fa fa-check" : "fa fa-times")"></i>

        //<div class='input-group-prepend'>
        //        <button class='btn btn-light btn-icon' title='Agregar item' data-toggle='index-form' data-model='TipoModel' type='button' data-codigo='@Html2.Codigo(new { CoEmpresa = Yoo.CoEmpresa, CoGrupo = EnuMaestro.Tipo.Maestro.Cargo, TxDescripcion = 'Cargo', EndFunctionWin = 'blog.loadAutor' })'><i class='ki ki-plus' ></i></button>
        //  </div>
        public static HtmlString ButtonIndex(this TipoSeleccionModel Seleccion, string IdContainer, string IdCombo)
        {
            //<div class="input-group-prepend">
            //               <button class="btn btn-light btn-icon" title="Agregar item" data-toggle="index-form" data-model="TipoModel" type="button" data-codigo='@Html2.Codigo(new { CoEmpresa = Yoo.CoEmpresa, CoGrupo = EnuMaestro.Tipo.Maestro.Cargo, TxDescripcion = "Cargo", EndFunctionWin = "blog.loadAutor" })'><i class="ki ki-plus"></i></button>
            //           </div>

            StringBuilder sb = new StringBuilder("<div class='input-group-prepend'>");
            //EnuMaestro.Tipo.Maestro.Cargo          
            string DataModel = null;
            string Codigo = null;

            if (Seleccion.CoTipoEntidad == EnuCommon.CoTipoEntidad.Tipo)
            {
                DataModel = "Tipo";
                Codigo = new { CoEmpresa = Yo.CoEmpresa, CoModulo = Seleccion.CoModulo, CoGrupo = Seleccion.CoGrupo, IdCombo = IdCombo, IdContainer = IdContainer }.Serializa();
            }
            if (Seleccion.CoTipoEntidad == EnuCommon.CoTipoEntidad.Persona)
            {
                DataModel = "Persona";
                Codigo = new { CoEmpresa = Yo.CoEmpresa, CoModulo = Seleccion.CoModulo, CoTipoPersona = Seleccion.CoTipoPersona, TxTitulo = Seleccion.TxTitulo, IdCombo = IdCombo, IdContainer = IdContainer }.Serializa();
            }


            sb.Append("<button class='btn btn-light btn-icon' title='Agregar registro' data-toggle='index-form' data-model='" +
                            DataModel + "Model' type='button' data-codigo='" + Codigo + "'><i class='fas fa-eye' ></i></button>");

            sb.Append("</div>");

            return new HtmlString(sb.ToString());
        }

        public static HtmlString Codigo(this object CustomAttributes)
        {
            //JsonSerializerOptions options = new JsonSerializerOptions
            //{
            //    AllowTrailingCommas = true,
            //    WriteIndented = false,
            //    IgnoreNullValues = true
            //};


            //string output = JsonSerializer.Serialize(customAtributes, options);



            return new HtmlString(CustomAttributes.Serializa());
        }


        public static HtmlString StateRow(this int? CoEstReg)
        {

            Button Btn = new Button();
            //string Title;
            //Icon Icon;
            if (CoEstReg == 1)
            {
                Btn.CoTipoBoton = EnuCommon.CoTipoBoton.Activo;
                Btn.TxTooltip = "Activo";
            }
            else if (CoEstReg == 0)
            {
                Btn.CoTipoBoton = EnuCommon.CoTipoBoton.Inactivo;
                Btn.TxTooltip = "Inactivo";
            }
            else
            {
                Btn.CoTipoBoton = EnuCommon.CoTipoBoton.Question;
                Btn.TxTooltip = "No existe";
            }
            //return new HtmlString(string.Format(DivDropDownr, sb.ToString()));
            return new HtmlString($"<i title='{Btn.TxTooltip}' class='{Btn.TxIcono} {Btn.TxIconoColor}' ></i>");
        }


        //public static TagBuilder ButtonDropSubHead(this List<Button> ButtonCol, int CoAlineacion = EnuCommon.Alineacion.Derecho)
        //{
        //    TagBuilder DivContenedor = new TagBuilder("div");
        //    DivContenedor.Attributes.Add("class", "dropdown dropdown-inline");
        //    DivContenedor.Attributes.Add("data-toggle-", "kt-tooltip");
        //    DivContenedor.Attributes.Add("title", "Acciones");
        //    DivContenedor.Attributes.Add("data-placement", "left");

        //    TagBuilder BtnIcon = new TagBuilder("a");
        //    BtnIcon.Attributes.Add("href", "#");
        //    BtnIcon.Attributes.Add("class", "btn btn-icon");
        //    BtnIcon.Attributes.Add("data-toggle", "dropdown");
        //    BtnIcon.Attributes.Add("aria-haspopup", "true");
        //    BtnIcon.Attributes.Add("aria-expanded", "false");
        //    BtnIcon.InnerHtml.AppendHtml("<svg xmlns='http://www.w3.org/2000/svg' xmlns:xlink='http://www.w3.org/1999/xlink' width='24px' height='24px' viewBox='0 0 24 24' version='1.1' class='kt-svg-icon kt-svg-icon--success kt-svg-icon--md'><g stroke='none' stroke-width='1' fill='none' fill-rule='evenodd'><polygon points='0 0 24 0 24 24 0 24' /><path d='M5.85714286,2 L13.7364114,2 C14.0910962,2 14.4343066,2.12568431 14.7051108,2.35473959 L19.4686994,6.3839416 C19.8056532,6.66894833 20,7.08787823 20,7.52920201 L20,20.0833333 C20,21.8738751 19.9795521,22 18.1428571,22 L5.85714286,22 C4.02044787,22 4,21.8738751 4,20.0833333 L4,3.91666667 C4,2.12612489 4.02044787,2 5.85714286,2 Z' fill='#000000' fill-rule='nonzero' opacity='0.3' /><path d='M11,14 L9,14 C8.44771525,14 8,13.5522847 8,13 C8,12.4477153 8.44771525,12 9,12 L11,12 L11,10 C11,9.44771525 11.4477153,9 12,9 C12.5522847,9 13,9.44771525 13,10 L13,12 L15,12 C15.5522847,12 16,12.4477153 16,13 C16,13.5522847 15.5522847,14 15,14 L13,14 L13,16 C13,16.5522847 12.5522847,17 12,17 C11.4477153,17 11,16.5522847 11,16 L11,14 Z' fill='#000000' /></g></svg>");

        //    TagBuilder DivButtons = new TagBuilder("div");
        //    DivButtons.Attributes.Add("class", "dropdown-menu dropdown-menu dropdown-menu-fit dropdown-menu-md dropdown-menu-" + (CoAlineacion == EnuCommon.Alineacion.Derecho ? "right" : "left"));


        //    TagBuilder UlButtons = new TagBuilder("ul");
        //    UlButtons.Attributes.Add("class", "kt-nav");

        //    DivButtons.InnerHtml.AppendHtml(UlButtons);

        //    UlButtons.InnerHtml.AppendHtmlLine("<li class='kt-nav__head'>Opciones adicionales:<i class='flaticon2-information' data-toggle='kt-tooltip' data-placement='right' title='Click para acceder a las opciones...'></i></li><li class='kt-nav__separator'></li>");


        //    foreach (Button Item in ButtonCol)
        //    {
        //        if (Item.CoTipoBoton == EnuCommon.CoTipoBoton.Separator)
        //        {
        //            TagBuilder LiSeparator = new TagBuilder("li");
        //            LiSeparator.Attributes.Add("class", "kt-nav__separator");
        //            UlButtons.InnerHtml.AppendHtml(LiSeparator);
        //        }
        //        else
        //        {
        //            TagBuilder LiItem = new TagBuilder("li");
        //            LiItem.Attributes.Add("class", "kt-nav__item");

        //            TagBuilder AItem = new TagBuilder("a");
        //            AItem.Attributes.Add("href", "#");



        //            if (Item.CoTipoBoton == EnuCommon.CoTipoBoton.Elimina)
        //            {
        //                AItem.Attributes.Add("data-toggle", Item.TxCommandCss);
        //                AItem.Attributes.Add("data-placement", "top");
        //                AItem.Attributes.Add("title", Item.Tooltip);
        //                AItem.Attributes.Add("class", "kt-nav__link");
        //            }
        //            else
        //            {
        //                AItem.Attributes.Add("class", "kt-nav__link" + (Item.CommandCss.NoNulo() ? " " + Item.CommandCss : ""));
        //                AItem.Attributes.Add("title", Item.Tooltip);
        //            }


        //            if (Item.CustomAtributes != null)
        //            {
        //                string output = Newtonsoft.Json.JsonConvert.SerializeObject(Item.CustomAtributes);
        //                AItem.Attributes.Add("data-codigo", output);
        //            }

        //            AItem.InnerHtml.AppendHtml(Item.Icon.GetIcon("kt-nav__link-icon"));

        //            if (Item.Value.NoNulo())
        //            {
        //                TagBuilder SpanValue = new TagBuilder("span");
        //                SpanValue.Attributes.Add("class", "kt-nav__link-text");
        //                SpanValue.InnerHtml.AppendLine(Item.Value);
        //                AItem.InnerHtml.AppendHtml(SpanValue);
        //            }

        //            if (Item.HtmlAttributes != null)
        //            {
        //                IDictionary<string, object> attributos = HtmlHelper.AnonymousObjectToHtmlAttributes(Item.HtmlAttributes);
        //                AItem.MergeAttributes(attributos);
        //            }


        //            LiItem.InnerHtml.AppendHtml(AItem);

        //            UlButtons.InnerHtml.AppendHtml(LiItem);
        //        }
        //    }

        //    DivContenedor.InnerHtml.AppendHtml(BtnIcon);
        //    DivContenedor.InnerHtml.AppendHtml(DivButtons);

        //    return DivContenedor;

        //}

        public static HtmlString MenuRow(this List<Button> ButtonCol, string NameSpace = null,  int CoAlineacion = EnuCommon.Alineacion.Derecho)
        {
            string DivDropDownr = @"<div class='dropdown dropdown-inline' data-toggle='tooltip' title='Acciones' data-placement='left'> 
                                        <a href='#' class='btn btn-clean btn-hover-light-primary btn-sm btn-icon' data-toggle='dropdown' aria-haspopup='true' aria-expanded='false'>
										    <i class='ki ki-bold-more-hor'></i>
										</a>
                                        <div class='dropdown-menu dropdown-menu-sm dropdown-menu-right'>
                                            <!--begin::Navigation-->
                                            <ul class='navi navi-hover'>
                                                <li class='navi-header pb-1'>
													<span class='text-primary text-uppercase font-weight-bold font-size-sm'>Acciones:</span>
											    </li>
                                                 {0}
                                            </ul>
                                             <!--begin::Navigation-->
                                        </div>
                                    </div>";
            

            string LiItemSeparator = @"<li class='navi-separator my-3'></li>";

            StringBuilder sb = new StringBuilder("");

            foreach (Button Item in ButtonCol)
            {
                // Leyenda 
                // {0} = TxUrl
                // {1} = TxTarget
                // {2} = TxDataCodigo
                // {3} = TxIconoColor
                // {4} = TxIcono
                // {5} = TxValue
                // {6} = TxTooltip
                // {7} = TxCommand


                if (Item.CoTipoBoton == EnuCommon.CoTipoBoton.Separator)
                {
                    sb.Append(LiItemSeparator);
                }
                else
                {
                    if (Item.Link == EnuCommon.CoTipoBoton.LinkBlank)
                    {
                        Item.TxTarget = "target='_blank'";
                    }
                    else if (Item.CoTipoBoton == EnuCommon.CoTipoBoton.LinkSelf)
                    {
                        Item.TxTarget = "target='_self'";
                    };

                    if (Item.CoTipoBoton == EnuCommon.CoTipoBoton.Check)
                    {
                        Button TmpItem = GetBotonEstado(Item.CustomAtributes); // CSS, Icon                 



                        //AItem.Attributes.Add("data-toggle", Item.CommandCss);
                        // AItem.Attributes.Add("data-placement", "top");
                        //AItem.Attributes.Add("title", TmpItem.CoTipoBoton == EnuCommon.CoTipoBoton.Activo ? "¿Activar?" : "¿Desactivar?");
                        //AItem.Attributes.Add("class", "navi-link dropdown-item");

                        Item.CoTipoBoton = TmpItem.CoTipoBoton;
                        //Item.TxTooltip = 
                        Item.TxValue = TmpItem.CoTipoBoton == EnuCommon.CoTipoBoton.Activo ? "¿Activar?" : "¿Desactivar?";
                        Item.TxTooltip = Item.TxValue;
                        Item.CustomAtributes = TmpItem.CustomAtributes;
                        
                    }
                    else if (Item.CoTipoBoton == EnuCommon.CoTipoBoton.Elimina)
                    {                      

                        Item.TxTooltip = "¿Eliminar?";
                    }
                    else
                    {

                    }


                    if (Item.CustomAtributes != null)
                    {
                        string output = Newtonsoft.Json.JsonConvert.SerializeObject(Item.CustomAtributes);
                        Item.TxDataCodigo = output;
                    }


                    if (Item.TxUrl != null)
                    {


                    }
                    else
                    {



                    }

                    string TxCommand = null;
                    if (Item.TxCommand != null)
                    {
                        if (Item.TxCommand.Contains("-"))
                        {
                            TxCommand = Item.TxCommand;
                        }
                        else
                        {
                            TxCommand = Item.TxCommand + (NameSpace != null ? "-" + NameSpace : "");
                        }
                    }

                    sb.Append($@"<li class='navi-item'>
							    <a href='{Item.TxUrl}' {Item.TxTarget} data-codigo='{Item.TxDataCodigo}' data-toggle='{TxCommand}' title={Item.TxTooltip} class='navi-link'>
								    <span class='navi-icon'>
									    <i class='{Item.TxIcono} {Item.TxIconoColor}'></i>
								    </span>
									<span class='navi-text'>{Item.TxValue}</span>
								</a>
							</li>");
                  
                }
            }


            return new HtmlString(string.Format(DivDropDownr, sb.ToString()));
          
        }

        private static Button GetBotonEstado(object CustomAtributes)
        {
            int CoEstReg = -1;
            if (CustomAtributes != null)
            {
                string output = Newtonsoft.Json.JsonConvert.SerializeObject(CustomAtributes);
                dynamic jsonObj = Newtonsoft.Json.JsonConvert.DeserializeObject(output);
                if (jsonObj["CoEstReg"] != null)
                {
                    CoEstReg = (int)jsonObj["CoEstReg"];
                }
                else { CoEstReg = 0; }
                jsonObj["CoEstReg"] = CoEstReg == 1 ? 0 : 1;
                CustomAtributes = jsonObj;
            }

            Button Boton = new Button() { CoTipoBoton = CoEstReg == 1 ? EnuCommon.CoTipoBoton.Inactivo : EnuCommon.CoTipoBoton.Activo };
            Boton.CustomAtributes = CustomAtributes;

            //c.Tooltip = (CoEstReg == 1 ? "¿Desactivar?" : "¿Activar?");

            return Boton;

        }

        public static TagBuilder button(this Button c)
        {
            TagBuilder tag = new TagBuilder("button");
            tag.Attributes.Add("type", "button");

            if (c.HtmlAttributes != null)
            {
                IDictionary<string, object> attributos = HtmlHelper.AnonymousObjectToHtmlAttributes(c.HtmlAttributes);
                tag.MergeAttributes(attributos);
            }

            if (c.CoTipoBoton == EnuCommon.CoTipoBoton.Check)
            {
                string Value = c.TxValue, Tooltip = c.TxTooltip;
                c = GetBotonEstado(c);
                c.TxValue = Value;
                c.TxTooltip = Tooltip;

                tag.Attributes.Add("data-toggle", c.TxCommand);
                //tag.Attributes.Add("data-placement", "top");
                tag.Attributes.Add("title", c.CoTipoBoton == EnuCommon.CoTipoBoton.Activo ? "¿Desactivar?" : "¿Activar?");

            }
            else if (c.CoTipoBoton == EnuCommon.CoTipoBoton.Elimina)
            {
                tag.Attributes.Add("data-toggle", c.TxCommand);
                //tag.Attributes.Add("data-placement", "top");
                tag.Attributes.Add("title", c.TxTooltip);
            }
            else
            {
                tag.Attributes.Add("data-toggle", c.TxCommand);
                tag.Attributes.Add("class", c.TxCss + (c.TxCommand.NoNulo() ? " " + c.TxCommand : ""));
                tag.Attributes.Add("title", c.TxTooltip);
            }

            if (c.CustomAtributes != null)
            {
                string output = Newtonsoft.Json.JsonConvert.SerializeObject(c.CustomAtributes);
                tag.Attributes.Add("data-codigo", output);
                // JsonSerializer.Serialize(output)
            }


            //TagBuilder Icon = c.Icon.GetIcon();
            if (c.TxIcono != null)
            {
                tag.InnerHtml.AppendHtmlLine($"<i class='{c.TxIcono} {c.TxIconoColor}' ></i>"); ;
            }


            if (c.CoSize == EnuCommon.Size.Standart || c.CoTipoBoton == EnuCommon.Size.Small)
            {
                tag.InnerHtml.AppendHtml(" " + c.TxValue);
            }


            return tag;
        }



    }
}