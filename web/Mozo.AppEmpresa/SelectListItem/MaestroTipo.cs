using Microsoft.AspNetCore.Mvc.Rendering;
using Mozo.AppEmpresa.Interface.Service;
using Mozo.BlEmpresa.Model;
using System.Collections.Generic;
using System.Linq;

namespace Mozo.AppEmpresa.SelectListItem
{
    public partial class Maestro
    {
        public class Tipo
        {

            public ITipoService _tipoService;

            public Tipo(ITipoService c)
            {
                _tipoService = c;
            }


            public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetAllHijo(TipoModel c)
            {
                IEnumerable<TipoModel> TipoCol = _tipoService.GetAllHijo(c);//  GetsSubTipoActivo(c);
                List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> r = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
                foreach (TipoModel Item in TipoCol)
                {
                    Microsoft.AspNetCore.Mvc.Rendering.SelectListItem item = new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem();
                    item.Value = Item.CoTipo.ToString();
                    item.Text = Item.NoTipo;
                    item.Selected = ((Item.FlDefault == 1) ? true : false);
                    r.Add(item);
                }
                return r;
            }

            public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetAll(TipoModel c, int CoTipoIncluye = 0, int FlSigla = 0)
            {
                IEnumerable<TipoModel> TipoCol = _tipoService.GetAll(c);// GetsActivo(c);
                if (CoTipoIncluye > 0)
                {
                    TipoCol = TipoCol.Where(x => x.NoSigla.Contains(CoTipoIncluye.ToString()));
                }
                List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> r = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
                foreach (TipoModel Item in TipoCol)
                {
                    Microsoft.AspNetCore.Mvc.Rendering.SelectListItem item = new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem();
                    item.Value = Item.CoTipo.ToString();
                    if (FlSigla == 0)
                    {
                        item.Text = Item.NoTipo;
                    }
                    else
                    {
                        item.Text = Item.NoSigla;
                    }

                    item.Selected = ((Item.FlDefault == 1) ? true : false);

                    r.Add(item);
                }
                return r;
            }


            public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> GetAllHijoXGrupo(TipoModel c)
            {
                IEnumerable<TipoModel> TipoCol = _tipoService.GetAllHijoXGrupo(c);// GetsSubTipoActivo(c);
                List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> r = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();

                var TipoKey = TipoCol.GroupBy(x => x.NoTipo); // group by state
                foreach (var group in TipoKey)
                {
                    // Create a SelectListGroup
                    SelectListGroup optionGroup = new SelectListGroup() { Name = group.Key };
                    // Add SelectListItem's
                    foreach (var item in group)
                    {
                        Microsoft.AspNetCore.Mvc.Rendering.SelectListItem Item = new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem();

                        //Item.Value = string.Concat(item.CoTipo.ToString(), "X", item.CoSubTipo);
                        Item.Value = item.CoSubTipo.ToString();

                        Item.Text = item.NoSubTipo;

                        //if (item.CoSubTipo == 0)
                        //{
                        //    Item.Text = item.NoTipo;
                        //}
                        //else
                        //{
                        //    Item.Text = item.NoSubTipo;
                        //}


                        Item.Selected = ((item.FlDefault == 1) ? true : false);

                        // var optionGroup = new SelectListGroup() { Name = group.Key };

                        Item.Group = optionGroup;

                        r.Add(Item);

                    }
                }



                return r;
            }


        }

    }

}
