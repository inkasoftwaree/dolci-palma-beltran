using System.Data;
namespace Mozo.Comun.Data
{
    public class Parameter
    {
        public ParameterDirection Direction
        {
            get;
            set;
        }

        public string Name
        {
            get;
            set;
        }

        public int Size
        {
            get;
            set;
        }

        public object Value
        {
            get;
            set;
        }

        public Parameter()
        {
        }

        public Parameter(string name, object value, ParameterDirection direction = ParameterDirection.Input)
        {
            this.Name = name;
            this.Value = value;
            this.Direction = direction;
        }

        public Parameter(string name, object value, int size, ParameterDirection direction = ParameterDirection.Input)
        {
            this.Name = name;
            this.Value = value;
            this.Direction = direction;
            this.Size = size;
        }
    }
}
