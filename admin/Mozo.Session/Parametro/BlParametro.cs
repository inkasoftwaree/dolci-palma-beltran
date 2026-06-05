using System.Collections.Generic;
using System.Data.SqlClient;
public class BlParametro : BlBase
{
	DaParametro data;
	
	public List<BeParametros> GetsActivo(BeParametros c)
	{
		List<BeParametros> r = new List<BeParametros>();
		SqlConnection cn = new SqlConnection(NoCadenaConexion);
		SqlDataReader dr = null;
		try {
			dr = data.GetsActivo(cn, c);
			while (dr.Read()) {
                BeParametros i = new BeParametros();
                i.CoParametro = dr.Num("CoParametro");
                i.NuOrden = dr.Num("NuOrden");
                i.NoCampo = dr.Text("NoCampo");
                i.NoValor = dr.Text("NoValor");
                i.NoNombre = dr.Text("NoNombre");
                i.NoSigla = dr.Text("NoSigla");
				r.Add(i);
			}
			return r;
		}  finally {
			pCloseDR(cn, dr);
		}
	}

	public BlParametro()	{
        data = new DaParametro();
	}

    //Destruir Objetos
    bool disposed = false;
    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
            //Objetos Administrados
            data.Dispose(); data = null;
        }
        //Objetos No Administrados
        disposed = true;
        base.Dispose(disposing);
    }

    ~BlParametro() { Dispose(false); }
    //Fin Destruir Objetos
}
