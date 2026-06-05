using Microsoft.Extensions.Configuration;
using System;
using System.IO;

public enum eEsquemaBD : int
{
    Ninguno = 0,
    Seguridad = 1,
    Planilla,
    Maestros,
    Condominio,
    Soporte,
    Gasto,
}

public enum eBD : int
{
    Ninguno = 0,
    Mozo = 1,
}

public class DaBase : IDisposable
{
    private SQL_Entity _CnHelper;

    private eBD _BD = eBD.Ninguno;

    public SQL_Entity CnHelper
    {
        get { return _CnHelper; }
        set { _CnHelper = value; }
    }

    public string NoCadenaConexion
    {
        get { return CadenaConexion(); }
    }

    public eEsquemaBD NoEsquema
    {
        set { CnHelper.NoEsquema = value.ToString(); }
    }


    public eBD BD
    {
        set
        {
            _BD = value;
            _CnHelper = new SQL_Entity(CadenaConexion());
            CnHelper.NoBaseDatos = value.ToString();
        }
    }

    public DaBase()
    {
        _BD = eBD.Mozo;
        _CnHelper = new SQL_Entity(CadenaConexion());
    }

    //public  DA_BASE(eBD _BD)
    //{
    //    NO_BD = _BD;
    //    _CnHelper = new SQL_Entity(NO_BD.ToString(), CO_Constante.KEY);
    //}


    private string CadenaConexion()
    {

        ConfigurationBuilder builder = new ConfigurationBuilder();
        builder.SetBasePath(Directory.GetCurrentDirectory());
        builder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        IConfigurationRoot configuration = builder.Build();
        IConfigurationSection d = configuration.GetSection("ConnectionStrings");
        return d.GetSection("CnMozo").Value;

    }

    //Destruir objetos
    private bool disposed = false;
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    public virtual void Dispose(bool disposing)
    {
        if (disposed) return;

        if (disposing)
        {
            //Objetos Administrados
            _CnHelper.Dispose(true); _CnHelper = null;
        }
        //Objetos No Administrados, Establecer campos grandes como Null.

        this.disposed = true;
    }

    ~DaBase() { Dispose(false); }
    //Fin Destruir objetos

}
