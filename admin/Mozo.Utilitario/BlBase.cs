using System;
using System.Data.SqlClient;
public class BlBase : IDisposable
{
    private DaBase DA_BASE;

    public BlBase()
    {
        DA_BASE = new DaBase();
    }
    //public BL_BASE(eBD BD )
    //{
    //    DA_BASE = new DA_BASE(BD);
    //}
    public string NoCadenaConexion
    {
        get { return DA_BASE.NoCadenaConexion; }
    }

    public static void pCloseDR(SqlConnection cn, SqlDataReader dr)
    {
        if (dr != null)
        {
            if (dr.IsClosed == false)
            {
                dr.Close();
            }
            dr.Dispose();
            dr = null;
        }
        cn.Close();
        cn.Dispose();
        cn = null;
    }


    //Destruir objetos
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
            DA_BASE.Dispose(true); DA_BASE = null;

        }
        //Objetos No Administrados, Establecer campos grandes como Null.

        this.disposed = true;
    }

    ~BlBase() { Dispose(false); }
    //Fin Destruir objetos
}
