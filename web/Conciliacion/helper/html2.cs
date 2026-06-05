using Microsoft.AspNetCore.Html;
using System.Text.Json;

namespace Boga.helper
{
    public static partial class Html2
    {
        public static HtmlString Codigo(this object customAtributes)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                AllowTrailingCommas = true,
                WriteIndented = false,
                IgnoreNullValues = true
            };

            string output = JsonSerializer.Serialize(customAtributes, options);
            return new HtmlString(output);
        }

    }
}
