using System;
using System.Runtime.Serialization;
[Serializable()]
[DataContract()]
public class BeFiltro
{
    [DataMember(EmitDefaultValue = false, Name = "value")]
    public object value { get; set; }
    [DataMember(EmitDefaultValue = false, Name = "property")] public string property { get; set; }
    [DataMember(EmitDefaultValue = false, Name = "operator")] public string Operator { get; set; }
    ~BeFiltro() { }

    //[JsonProperty(PropertyName = "login")]

}