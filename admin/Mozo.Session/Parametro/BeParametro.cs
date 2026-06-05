using System;
using System.Runtime.Serialization;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[IT]	21/08/2018	Created
///</history>
///

[Serializable()]
[DataContract()]
public class BeParametro : BeBase
{
  

    [DataMember(EmitDefaultValue = false, Name = "NuOrden")] public int NuOrden { get; set; } 
    [DataMember(EmitDefaultValue = false, Name = "NoCampo")] public string NoCampo { get; set; }
    [DataMember(EmitDefaultValue = false, Name = "NoValor")] public string NoValor { get; set; }
    [DataMember(EmitDefaultValue = false, Name = "NoSigla")] public string NoSigla { get; set; }
    [DataMember(EmitDefaultValue = false, Name = "NoNombre")] public string NoNombre { get; set; }

    bool disposed = false;


    public BeParametro()
    {
       
    }

    protected override void Dispose(bool disposing)
    {
        if (disposed) return;
        if (disposing)
        {
        }
        disposed = true;
    }
    ~BeParametro() { Dispose(false); }
}