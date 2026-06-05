using System.ComponentModel;

namespace Mozo.Comun.Helper.Enu
{
    [Description("Seleccion grupos de soporte")]
    public class GrupoSeleccionModel
    {
        [Description("Grupo")]
        public int CoGrupo;

        [Description("Titulo del Grupo")]
        public string TxTitulo;
    }

    public static class EnuSoporte
    {
        public static class Grupo
        {          
            public static GrupoSeleccionModel Soporte = new GrupoSeleccionModel() { CoGrupo = 1, TxTitulo = "Soporte técnico" };
            public static GrupoSeleccionModel Sistema = new GrupoSeleccionModel() { CoGrupo = 2, TxTitulo = "Soporte de sistemas" };
            public static GrupoSeleccionModel Estadistica = new GrupoSeleccionModel() { CoGrupo = 3, TxTitulo = "Soporte de estadisticas" };
        }
    }


}

