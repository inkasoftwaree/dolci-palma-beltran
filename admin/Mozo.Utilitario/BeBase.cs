using Mozo.Comun.Helper.Global;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

[Serializable()]
public class BeBase : IDisposable
{
    [JsonPropertyName("FlOpciones")] public int FlOpciones { get; set; }

    // [JsonPropertyName("CoEmpresa")] public int CoEmpresa { get; set; }
    [JsonPropertyName("CoEmpresa")] public int CoEmpresa { get; set; }
    //public static BeBase Parse(string json) => System.Text.Json.JsonSerializer.Deserialize<BeBase>(json);

    [JsonPropertyName("page")] public int page { get; set; }

    [JsonPropertyName("limit")] public int limit { get; set; }


    private string _filter;

    [JsonPropertyName("filter")]
    public string filter
    {
        get { return _filter; }
        set
        {
            if (value.NoNulo())
            {
                _filter = value;
                FILTRO_COL = value.DesSerializarLista<BeFiltro>();
            }
            else { _filter = null; }
        }
    }

    [JsonPropertyName("CoTipoPredio")] public int CoTipoPredio { get; set; }



    [JsonPropertyName("NoTipoPredio")] public string NoTipoPredio { get; set; }

    private string _sort;
    [JsonPropertyName("sort")]
    public string sort
    {
        get { return _sort; }
        set
        {
            if (value.NoNulo())
            {
                _sort = value;
                ORDEN_COL = value.DesSerializarLista<BeOrden>();

            }
            else { _sort = null; }
        }
    }
    [JsonPropertyName("TxArchivoNombrePre")] public string TxArchivoNombrePre { get; set; }

    [JsonPropertyName("FILTRO_COL")] public List<BeFiltro> FILTRO_COL { get; set; }
    [JsonPropertyName("ORDEN_COL")] public List<BeOrden> ORDEN_COL { get; set; }


    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [JsonPropertyName("NoClaveNuevo")] public string NoClaveNuevo { get; set; }

    [JsonPropertyName("CoTabPermiso")] public int CoTabPermiso { get; set; }
    [JsonPropertyName("CoTabPredio")] public int CoTabPredio { get; set; }

    [JsonPropertyName("CoTabEdificio")] public int CoTabEdificio { get; set; }
    [JsonPropertyName("CoCalculo")] public int CoCalculo { get; set; }
    [JsonPropertyName("CoPredioAlquiler")] public int CoPredioAlquiler { get; set; }


    [JsonPropertyName("QtArea")] public decimal QtArea { get; set; }
    [JsonPropertyName("FlAlquilado")] public int? FlAlquilado { get; set; }

    //Calculo de los predios y edificios



    [JsonPropertyName("NoTipoCalculo")] public string NoTipoCalculo { get; set; }

    [JsonPropertyName("NoFuncion")] public string NoFuncion { get; set; }

    [JsonPropertyName("CoEstadoPagina")] public int CoEstadoPagina { get; set; }

    [JsonPropertyName("NoEstReg")] public string NoEstReg { get; set; }
    [JsonPropertyName("CoSitReg")] public int CoSitReg { get; set; }
    //Propiedades de Generales


    [JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }

    [JsonPropertyName("CoUsuario")] public int CoUsuario { get; set; }


    [JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
    [JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }
    [JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
    [JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
    [JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
    [JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }


    [JsonPropertyName("GetCodigoJSON")] public string GetCodigoJSON { get; set; }
    [JsonPropertyName("CoModulo")] public int CoModulo { get; set; }
    // [JsonPropertyName("CoUsuario")] public int CoUsuario { get; set; }
    [JsonPropertyName("NoModulo")] public string NoModulo { get; set; }

    [JsonPropertyName("NoArea")] public string NoArea { get; set; }
    [JsonPropertyName("NoAreaSigla")] public string NoAreaSigla { get; set; }
    [JsonPropertyName("NoEmpresa")] public string NoEmpresa { get; set; }

    [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
    [JsonPropertyName("NuPaginaActual")] public int NUPAGINAACTUAL { get; set; }
    [JsonPropertyName("NuRegistro")] public int NuRegistro { get; set; }
    //Private _NO_USUARIO As String
    //'<DataMember(EmitDefaultValue:=False, Name:="NoUsuario")> <ATRIBUTO_PROPIEDAD("txtNO_USUARIO")> Public Property NoUsuario() As String

    [JsonPropertyName("NoUsuario")] public string NoUsuario { get; set; }

    [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }


    [JsonPropertyName("NoClave")] public string NoClave { get; set; }

    //public bool FL_ENCONTRADO { get; set; }
    [JsonPropertyName("CoEstReg")] public int CoEstReg { get; set; }

    //Propiedades de Articulo
    [JsonPropertyName("NoModelo")] public string NoModelo { get; set; }
    [JsonPropertyName("NoArticulo")] public string NoArticulo { get; set; }

    [JsonPropertyName("NoMarca")] public string NoMarca { get; set; }
    [JsonPropertyName("NoSubFamilia")] public string NoSubFamilia { get; set; }
    [JsonPropertyName("NoFamilia")] public string NoFamilia { get; set; }


    [JsonPropertyName("CoTipoDocumento")] public int CoTipoDocumento { get; set; }
    [JsonPropertyName("NuSerie")] public string NuSerie { get; set; }
    [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }
    [JsonPropertyName("FeDocumento")] public string FeDocumento { get; set; }
    [JsonPropertyName("NuDocumento")] public string NuDocumento { get; set; }

    //Propiedades de la Persona
    [JsonPropertyName("NoPersona")] public string NoPersona { get; set; }
    [JsonPropertyName("NoApellidoP")] public string NoApellidoP { get; set; }
    [JsonPropertyName("NoApellidoM")] public string NoApellidoM { get; set; }

    [JsonPropertyName("FeAlta")] public string FeAlta { get; set; }
    [JsonPropertyName("CoEstadoCivil")] public int CoEstadoCivil { get; set; }
    [JsonPropertyName("CoSexo")] public int CoSexo { get; set; }


    [JsonPropertyName("CoPersona")] public int CoPersona { get; set; }
    [JsonPropertyName("CoPersonaPadre")] public int CoPersonaPadre { get; set; }
    [JsonPropertyName("FeNacimiento")] public string FeNacimiento { get; set; }
    [JsonPropertyName("NoWeb")] public string NoWeb { get; set; }
    [JsonPropertyName("NoCodigoPostal")] public string NoCodigoPostal { get; set; }

    [JsonPropertyName("CoRubro")] public int CoRubro { get; set; }




    // [JsonPropertyName("NoTelefono")] public string NoTelefono { get; set; }
    // [JsonPropertyName("NoCorreo")] public string NoCorreo { get; set; }



    public string NoNombreCompleto
    {
        get { return string.Concat(NoPersona, " ", NoApellidoP, " ", NoApellidoM); }
    }

    [JsonPropertyName("NoCompletoProveedor")] public string NoCompletoProveedor { get; set; }

    [JsonPropertyName("NoCompletoTrabajador")] public string NoCompletoTrabajador { get; set; }
    [JsonPropertyName("NoCompletoCliente")] public string NoCompletoCliente { get; set; }
    [JsonPropertyName("NoCompletoInquilino")] public string NoCompletoInquilino { get; set; }
    [JsonPropertyName("NoTipoDocumentoSiglaInquilino")] public string NoTipoDocumentoSiglaInquilino { get; set; }
    [JsonPropertyName("NuDocumentoInquilino")] public string NuDocumentoInquilino { get; set; }

    [JsonPropertyName("NoCompletoPropietario")] public string NoCompletoPropietario { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaPropietario")] public string NoTipoDocumentoSiglaPropietario { get; set; }
    [JsonPropertyName("NuDocumentoPropietario")] public string NuDocumentoPropietario { get; set; }

    //Propiedades Ventas y Compras	
    // [JsonPropertyName("DOC_VENTA_LOTE")] public BE_DOCUMENTO DOC_VENTA_LOTE { get; set; }
    // [JsonPropertyName("DOC_VENTA")] public BE_DOCUMENTO DOC_VENTA { get; set; }
    // [JsonPropertyName("DOC_COMPRA")] public BE_DOCUMENTO DOC_COMPRA { get; set; }
    // [JsonPropertyName("DOC_GUIA")] public BE_DOCUMENTO DOC_GUIA { get; set; }

    [JsonPropertyName("FlDetalle")] public int FlDetalle { get; set; }

    [JsonPropertyName("NoTipoDocumento")] public string NoTipoDocumento { get; set; }
    [JsonPropertyName("NoTipoDocumentoSigla")]
    public string NoTipoDocumentoSigla { get; set; }


    [JsonPropertyName("ArchivoCol")] public List<BeArchivo> ArchivoCol { get; set; }
    //Destruir objetos
    [JsonPropertyName("CoTipoPersona")] public int CoTipoPersona { get; set; }


    [JsonPropertyName("CoTipoPagina")] public int CoTipoPagina { get; set; }




    private bool disposed = false;
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (disposed) return;

        if (disposing)
        {
            //Objetos Administrados
            //DOC_VENTA = null;
            //DOC_COMPRA = null;
            //DOC_GUIA = null;
            //DOC_VENTA_LOTE = null;
            //FILTRO_COL = null;
            //ORDEN_COL = null;
        }
        //Objetos No Administrados, Establecer campos grandes como Null.
        NoCompletoTrabajador = null;
        this.disposed = true;
    }

    ~BeBase() { Dispose(false); }
    //Fin Destruir objetos

    public BeBase()
    {
        //DOC_VENTA = new BE_DOCUMENTO();
        //DOC_COMPRA = new BE_DOCUMENTO();
        //DOC_GUIA = new BE_DOCUMENTO();
        //DOC_VENTA_LOTE = new BE_DOCUMENTO();
        //FILTRO_COL = new List<BeFiltro>();
        //ORDEN_COL = new List<BeOrden>();

    }
}



public class BE_PARAMETRO_FORMATOFECHA
{


    [JsonPropertyName("TXFORMATOENTRADA")] public string TXFORMATOENTRADA { get; set; }
    [JsonPropertyName("TXFORMATOSALIDA")] public string TXFORMATOSALIDA { get; set; }
    [JsonPropertyName("FECALCULO")] public DateTime FECALCULO { get; set; }
    [JsonPropertyName("TXFECHAENTRADA")] public string TXFECHAENTRADA { get; set; }
    [JsonPropertyName("FORMATOFECHACOL")] public List<BE_FORMATOFECHA> FORMATOFECHACOL { get; set; }

    [JsonPropertyName("NUANNO")] public int NUANNO { get; set; }
    [JsonPropertyName("NUMES")] public int NUMES { get; set; }
    [JsonPropertyName("NUDIA")] public int NUDIA { get; set; }
    [JsonPropertyName("NUHORA")] public int NUHORA { get; set; }
    [JsonPropertyName("NUMINUTO")] public int NUMINUTO { get; set; }
    [JsonPropertyName("NUSEGUNDO")] public int NUSEGUNDO { get; set; }

}
public class BE_FORMATOFECHA
{
    [JsonPropertyName("TXTIPOFORMATO")] public string TXTIPOFORMATO { get; set; }
    [JsonPropertyName("IDTIPODATO")] public int IDTIPODATO { get; set; }
    [JsonPropertyName("TXVALOR")] public string TXVALOR { get; set; }
    [JsonPropertyName("NUCARACTERINICIAL")] public int NUCARACTERINICIAL { get; set; }
    [JsonPropertyName("NUCARACTERES")] public int NUCARACTERES { get; set; }
    [JsonPropertyName("TXSIGLA")] public string TXSIGLA { get; set; }
    [JsonPropertyName("NUORDEN")] public int NUORDEN { get; set; }

}

public class Option
{
    [JsonPropertyName("text")] public string text { get; set; }
    [JsonPropertyName("id")] public string id { get; set; }
}