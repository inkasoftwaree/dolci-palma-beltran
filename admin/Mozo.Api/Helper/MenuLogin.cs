using Microsoft.AspNetCore.Html;
using Mozo.AppLogin.Interface.Service;
using Mozo.Model.Seguridad;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.util;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.Api.Helper
{
    public static class MenuLogin
    {
        public static List<ModuloUsuarioModel> GetAllModulo(
            ModuloUsuarioModel Usuario
            , IModuloUsuarioService _serviceModuloUsuario
            , IMenuService _serviceMenu
            , IPaginaService _servicePagina
            )
        {
            List<ModuloUsuarioModel> ModuloUsuarioCol = _serviceModuloUsuario.GetAllPersona(new ModuloUsuarioModel() { CoEmpresa = Usuario.CoEmpresa, CoPersona = Usuario.CoPersona}).ToList();
            //ModuloUsuarioCol.Sort(new Sorter<ModuloUsuarioModel>("NuOrden"));
            //if (c.CoUsuario != -1)
            //{
            //    ModuloUsuarioCol = ModuloUsuarioCol.Where(x => x.CoModulo != -1);
            //}

            foreach (ModuloUsuarioModel ModuloUsuario in ModuloUsuarioCol)
            {
                if (ModuloUsuario.CoModulo == -1)
                {
                    ModuloUsuario.MenuCol = GetAllMenuSecurity();
                }
                else if (ModuloUsuario.CoModulo == -2)
                {
                    ModuloUsuario.MenuCol = GetAllMenuMaster();
                }
                else
                {
                    ModuloUsuario.MenuCol = _serviceMenu._GetAll(new MenuModel() { CoEmpresa = Usuario.CoEmpresa, CoPersona = ModuloUsuario.CoPersona, CoModulo = ModuloUsuario.CoModulo }).ToList();
                    //ModuloUsuario.MenuCol.Sort(new Sorter<MenuModel>("NuOrden"));// .OrderBy(x => x.NuOrden);

                    List<PaginaModel> PaginalCol = _servicePagina.GetAllPagina(new PaginaModel() { CoEmpresa = Usuario.CoEmpresa, CoPersona = ModuloUsuario.CoPersona, CoModulo = ModuloUsuario.CoModulo }).ToList();
                    //PaginalCol.Sort(new Sorter<PaginaModel>("NuOrden"));

                    List<SubPaginaModel> SubPaginaCol = _servicePagina.GetAllSubPagina(new SubPaginaModel() { CoEmpresa = Usuario.CoEmpresa, CoPersona = ModuloUsuario.CoPersona, CoModulo = ModuloUsuario.CoModulo }).ToList();
                    //SubPaginaCol.Sort(new Sorter<SubPaginaModel>("NuOrden"));

                    List<PaginaFlotanteModel> PaginaFlotanteCol = _servicePagina.GetAllPaginaFlotante(new PaginaFlotanteModel() { CoEmpresa = Usuario.CoEmpresa, CoPersona = ModuloUsuario.CoPersona, CoModulo = ModuloUsuario.CoModulo }).ToList();

                    List<ServicioWebModel> ServicioWebCol = _servicePagina.GetAllServicioWeb(new ServicioWebModel() { CoEmpresa = Usuario.CoEmpresa, CoPersona = ModuloUsuario.CoPersona, CoModulo = ModuloUsuario.CoModulo }).ToList();

                    foreach (MenuModel Menu in ModuloUsuario.MenuCol)
                    {
                        Menu.PaginalCol = PaginalCol.FindAll(x => x.CoMenu == Menu.CoMenu && x.CoTipoPagina == EnuSeguridad.TipoPagina.Pagina && (x.CoPaginaPadre == 0 || x.CoPaginaPadre == null));

                        foreach (PaginaModel Pagina in Menu.PaginalCol)
                        {
                            Pagina.SubPaginaCol = SubPaginaCol.FindAll(x => x.CoMenu == Pagina.CoMenu && x.CoPaginaPadre == Pagina.CoPagina);

                            Pagina.PaginaFlotanteCol = PaginaFlotanteCol.FindAll(x => x.CoMenu == Pagina.CoMenu && x.CoPaginaPadre == Pagina.CoPagina);
                            Pagina.ServicioWebCol = ServicioWebCol.FindAll(x => x.CoMenu == Pagina.CoMenu && x.CoPaginaPadre == Pagina.CoPagina);

                            foreach (SubPaginaModel SubPagina in Pagina.SubPaginaCol)
                            {
                                SubPagina.PaginaFlotanteCol = PaginaFlotanteCol.FindAll(x => x.CoMenu == SubPagina.CoMenu && x.CoPaginaPadre == SubPagina.CoPagina);
                                SubPagina.ServicioWebCol = ServicioWebCol.FindAll(x => x.CoMenu == SubPagina.CoMenu && x.CoPaginaPadre == SubPagina.CoPagina);
                            }
                        }
                    }

                }
            }

            // ModuloUsuarioCol.Sort(new Sorter<ModuloUsuarioModel>("NuOrden"));
            return ModuloUsuarioCol;

        }


        private static List<MenuModel> GetAllMenuMaster()
        {

            MenuModel Menu = new MenuModel() { CoModulo = -2, CoMenu = -2, NoMenu = "Mantenimiento", NuOrden = -1 };

            Menu.PaginalCol = new List<PaginaModel>() {
                new PaginaModel {
                            CoModulo =-2, CoTipoPagina= 1, CoPagina = -101, NoArea = "Maestro", NoControlador = "Empresa", NoAccion = "Index", NoOpcion = "Empresa", NuOrden = 1,
                            PaginaFlotanteCol = new List<PaginaFlotanteModel>()
                                    {
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -101,CoTipoPagina= 3,  CoPagina= -1001, NoArea = "Maestro", NoControlador = "Empresa", NoAccion = "Gets"} ,
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -101,CoTipoPagina= 3,  CoPagina= -1002, NoArea = "Maestro", NoControlador = "Empresa", NoAccion = "Get"}
                                    },
                            ServicioWebCol = new List<ServicioWebModel>()
                                    {
                                         new ServicioWebModel {CoModulo =-2,CoPaginaPadre= -101,CoTipoPagina= 4,  CoPagina= -2001, NoArea = "Maestro", NoControlador = "EmpresaApi", NoAccion = "*"}
                                    }
                        },
                new PaginaModel {
                            CoModulo =-2, CoTipoPagina= 1, CoPagina = -201, NoArea = "Maestro", NoControlador = "Local", NoAccion = "Index", NoOpcion = "Local", NuOrden = 2,
                            PaginaFlotanteCol = new List<PaginaFlotanteModel>()
                                    {
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -201,CoTipoPagina= 3,  CoPagina= -3001, NoArea = "Maestro", NoControlador = "Local", NoAccion = "Gets"} ,
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -201,CoTipoPagina= 3,  CoPagina= -3002, NoArea = "Maestro", NoControlador = "Local", NoAccion = "Get"}
                                    },
                            ServicioWebCol = new List<ServicioWebModel>()
                                    {
                                         new ServicioWebModel {CoModulo =-2,CoPaginaPadre= -201,CoTipoPagina= 4,  CoPagina= -4001, NoArea = "Maestro", NoControlador = "LocalApi", NoAccion = "*"}
                                    }
                        },
                 new PaginaModel {
                            CoModulo =-2,CoTipoPagina= 1,    CoPagina = -301, NoArea = "Maestro", NoControlador = "Parametros", NoAccion = "Index", NoOpcion = "Parametros", NuOrden = 3,
                            PaginaFlotanteCol = new List<PaginaFlotanteModel>()
                                    {
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -301,CoTipoPagina= 3,  CoPagina= -5001, NoArea = "Maestro", NoControlador = "Parametros", NoAccion = "Gets"} ,
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -301,CoTipoPagina= 3,  CoPagina= -5002, NoArea = "Maestro", NoControlador = "Parametros", NoAccion = "Get"}
                                    },
                            ServicioWebCol = new List<ServicioWebModel>()
                                    {
                                         new ServicioWebModel {CoModulo =-2,CoPaginaPadre= -301,CoTipoPagina= 4,  CoPagina= -6001, NoArea = "Maestro", NoControlador = "ParametrosApi", NoAccion = "*"}
                                    }
                        },
                  new PaginaModel {
                            CoModulo =-2, CoTipoPagina= 1,  CoPagina = -401, NoArea = "Maestro", NoControlador = "Persona", NoAccion = "Index", NoOpcion = "Persona", NuOrden = 4,
                            PaginaFlotanteCol = new List<PaginaFlotanteModel>()
                                    {
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 3,  CoPagina= -7001, NoArea = "Maestro", NoControlador = "Persona", NoAccion = "Gets"} ,
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 3,  CoPagina= -7002, NoArea = "Maestro", NoControlador = "Persona", NoAccion = "Get"},

                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 3,  CoPagina= -7003, NoArea = "Maestro", NoControlador = "TelCor", NoAccion = "_ItemTelCor"},
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 3,  CoPagina= -7004, NoArea = "Maestro", NoControlador = "TelCor", NoAccion = "Get"},
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 3,  CoPagina= -7005, NoArea = "Maestro", NoControlador = "TelCor", NoAccion = "Gets"},

                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 3,  CoPagina= -7006, NoArea = "Maestro", NoControlador = "TipoPersona", NoAccion = "Gets"}
                                    },
                            ServicioWebCol = new List<ServicioWebModel>()
                                    {
                                         new ServicioWebModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 4,  CoPagina= -8001, NoArea = "Maestro", NoControlador = "PersonaApi", NoAccion = "*"},
                                         new ServicioWebModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 4,  CoPagina= -8002, NoArea = "Maestro", NoControlador = "TelCorApi", NoAccion = "*"},
                                         new ServicioWebModel {CoModulo =-2,CoPaginaPadre= -401,CoTipoPagina= 4,  CoPagina= -8003, NoArea = "Maestro", NoControlador = "TipoPersonaApi", NoAccion = "*"}
                                    }
                        },
                   new PaginaModel {
                            CoModulo =-2, CoTipoPagina= 1,   CoPagina = -501, NoArea = "Maestro", NoControlador = "Tipo", NoAccion = "Index", NoOpcion = "Tipo", NuOrden = 5,
                            PaginaFlotanteCol = new List<PaginaFlotanteModel>()
                                    {
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -501,CoTipoPagina= 3,  CoPagina= -9001, NoArea = "Maestro", NoControlador = "Tipo", NoAccion = "Gets"} ,
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -501,CoTipoPagina= 3,  CoPagina= -9002, NoArea = "Maestro", NoControlador = "Tipo", NoAccion = "Get"},

                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -501,CoTipoPagina= 3,  CoPagina= -9003, NoArea = "Maestro", NoControlador = "Tipo", NoAccion = "GetsHijo"},
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -501,CoTipoPagina= 3,  CoPagina= -9004, NoArea = "Maestro", NoControlador = "Tipo", NoAccion = "GetHijo"},
                                         new PaginaFlotanteModel {CoModulo =-2,CoPaginaPadre= -501,CoTipoPagina= 3,  CoPagina= -9005, NoArea = "Maestro", NoControlador = "Tipo", NoAccion = "IndexHijo"},
                                    },
                            ServicioWebCol = new List<ServicioWebModel>()
                                    {
                                         new ServicioWebModel {CoModulo =-2,CoPaginaPadre= -501,CoTipoPagina= 4,  CoPagina= -10001, NoArea = "Maestro", NoControlador = "TipoApi", NoAccion = "*"}
                                    }
                        },
            };


            return new List<MenuModel>() { Menu };
        }


        private static List<MenuModel> GetAllMenuSecurity()
        {

            MenuModel Menu = new MenuModel() { CoModulo = -1, CoMenu = -1, NoMenu = "Mantenimiento", NuOrden = -2 };

            Menu.PaginalCol = new List<PaginaModel>() {
                new PaginaModel {
                    CoModulo =-1, CoTipoPagina= 1,CoPagina=-1001, NoArea = "Seguridad", NoControlador = "Modulo", NoAccion = "Index", NoOpcion = "Modulo", NuOrden=1,
                     PaginaFlotanteCol = new List<PaginaFlotanteModel>()
                     {
                            new PaginaFlotanteModel {CoModulo =-1,CoPaginaPadre= -1001,CoTipoPagina= 3, CoPagina=-5, NoArea = "Seguridad", NoControlador = "Menu", NoAccion = "Index" } ,
                            new PaginaFlotanteModel {CoModulo =-1,CoPaginaPadre= -1001,CoTipoPagina= 3, CoPagina=-6, NoArea = "Seguridad", NoControlador = "Pagina", NoAccion = "Index"},
                            new PaginaFlotanteModel {CoModulo =-1,CoPaginaPadre= -1001,CoTipoPagina= 3, CoPagina=-7, NoArea = "Seguridad", NoControlador = "Privilegio", NoAccion = "Index" } ,
                            new PaginaFlotanteModel {CoModulo =-1,CoPaginaPadre= -1001,CoTipoPagina= 3, CoPagina=-8, NoArea = "Seguridad", NoControlador = "Persona", NoAccion = "Index" },
                            new PaginaFlotanteModel {CoModulo =-1,CoPaginaPadre= -1001,CoTipoPagina= 3, CoPagina=-9, NoArea = "Seguridad", NoControlador = "Permiso", NoAccion = "Index", },
                            new PaginaFlotanteModel {CoModulo =-1,CoPaginaPadre= -1001,CoTipoPagina= 3, CoPagina=-10, NoArea = "Seguridad", NoControlador = "ModuloUsuario", NoAccion = "Index"},
                            new PaginaFlotanteModel {CoModulo =-1,CoPaginaPadre= -1001,CoTipoPagina= 3, CoPagina=-11, NoArea = "Maestro", NoControlador = "Persona", NoAccion = "Get"}
                     },
                     ServicioWebCol = new List<ServicioWebModel>()
                     {
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-12, NoArea = "Seguridad", NoControlador = "MenuApi", NoAccion = "*" } ,
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-13, NoArea = "Seguridad", NoControlador = "ModuloApi", NoAccion = "*" } ,
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-14, NoArea = "Seguridad", NoControlador = "ModuloUsuarioApi", NoAccion = "*" } ,
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-15, NoArea = "Seguridad", NoControlador = "PaginaApi", NoAccion = "*" } ,
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-16, NoArea = "Seguridad", NoControlador = "PerfilApi", NoAccion = "*" } ,
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-17, NoArea = "Seguridad", NoControlador = "PermisoApi", NoAccion = "*" } ,
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-18, NoArea = "Seguridad", NoControlador = "PersonaApi", NoAccion = "*" } ,
                             new ServicioWebModel {CoModulo =-1,CoPaginaPadre= -1001,CoPagina=-19, NoArea = "Seguridad", NoControlador = "PrivilegioApi", NoAccion = "*" }
                      }
                },
                new PaginaModel {
                    CoModulo =-1,CoTipoPagina= 1,CoPagina=-1002,  NoArea = "Seguridad", NoControlador = "Opcion", NoAccion = "Index", NoOpcion = "Opciones", NuOrden=2

                },
                new PaginaModel {
                    CoModulo =-1,CoTipoPagina= 1,CoPagina=-1003,  NoArea = "Seguridad", NoControlador = "Perfil", NoAccion = "Index", NoOpcion = "Perfiles", NuOrden=3
                },
                new PaginaModel {
                    CoModulo =-1,CoTipoPagina= 1,CoPagina=-1004,  NoArea = "Seguridad", NoControlador = "Permiso", NoAccion = "Index", NoOpcion = "Accesos", NuOrden=4
                }
        };

            return new List<MenuModel>() { Menu };
        }





    }
}
