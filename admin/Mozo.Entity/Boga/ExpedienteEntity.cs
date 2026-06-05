namespace Mozo.Entity.Boga
{
    public class ExpedienteEntity : BaseEntity
    {

        //       Materia.NoTipo As NoMateria,
        //SubMateria.NoTipo As NoSubMateria,
        //Estado.NoTipo As NoEstado,
        //Area.NoTipo As NoArea,
        //Responsable.NoPersona,
        //Responsable.NoApellidoP,
        //Responsable.NoApellidoM,

        public string NoResponsable { get; set; }
        public string NoMateria { get; set; }
        public string NoSubMateria { get; set; }
        public string NoEstado { get; set; }

       public string NoArea { get; set; }
       public string NoAreaSigla { get; set; }

        //public string NoArea { get; set; }
        //public string NoPersona { get; set; }
        //public string NoApellidoP { get; set; }
        //public string NoApellidoM { get; set; }

        public int? CoExpediente { get; set; }
        public int? CoMateria { get; set; }
        public int? CoSubMateria { get; set; }
        public int? NuExpediente { get; set; }
        public int? NuAnno { get; set; }
        public string FeExpediente { get; set; }
        public string TxDescripcion { get; set; }
        public int? CoEstado { get; set; }
        public int? CoArea { get; set; }

        public int? CoResponsable { get; set; }


        public int? FlVisualiza { get; set; }
    }
}