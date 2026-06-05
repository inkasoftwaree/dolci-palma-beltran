using Mozo.Comun.Helper.Enu;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
using System.Web;

namespace Mozo.Comun.Helper.Global
{


    public static partial class Glo
    {

        public static string ToParam(this object obj)
        {
            var properties = from p in obj.GetType().GetProperties()
                             where p.GetValue(obj, null) != null
                             select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(obj, null).ToString());

            return string.Join("&", properties.ToArray());
        }

        public static List<T> AsNotNull<T>(this List<T> original)
        {
            if (original == null) { return new List<T>(); }
            else { return original; }
            //return original ?? Enumerable.Empty<T>();
        }
        public static IEnumerable<T> AsNotNull<T>(this IEnumerable<T> original)
        {
            return original ?? Enumerable.Empty<T>();
        }

  

        public static string Serializa(this Object Obj)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                AllowTrailingCommas = true,
                WriteIndented = false,
                IgnoreNullValues = true
            };

            return JsonSerializer.Serialize(Obj, options);
        }


        public static List<T> DeserializaLista<T>(this string TxData)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                AllowTrailingCommas = true,
                WriteIndented = true,
                IgnoreNullValues = true
            };
            return JsonSerializer.Deserialize<List<T>>(TxData, options);
        }

        public static T Deserializa<T>(this string TxData)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                AllowTrailingCommas = true
            };
            return JsonSerializer.Deserialize<T>(TxData, options);
        }


        public static async Task<T> DeserializaStream<T>(this Stream stream)
        {
            if (stream == null || stream.CanRead == false)
                return default(T);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                AllowTrailingCommas = true
            };

            return await  JsonSerializer.DeserializeAsync<T>(stream, options);
            //return result;

            //using (var jtr = new JsonSerializer(sr))
            //{
            //    JsonSerializer sjs = new JsonSerializer();
            //    var searchResult = js.Deserialize<T>(jtr);
            //    return searchResult;
            //}
        }

        public static async Task<string> StreamToStringAsync(Stream stream)
        {
            string content = null;

            if (stream != null)
                using (var sr = new StreamReader(stream))
                    content = await sr.ReadToEndAsync();

            return content;
        }

        public static string GetQueryString2(this object obj)
        {
            var properties = from p in obj.GetType().GetProperties()
                             where p.GetValue(obj, null) != null
                             select p.Name + "=" + HttpUtility.UrlEncode(p.GetValue(obj, null).ToString());

            return string.Join("&", properties.ToArray());
        }

        //private static readonly JsonSerializerOptions Options = new JsonSerializerOptions();

        //private static async Task<T> Deserialize<T>(HttpResponseMessage response)
        //{
        //    var contentStream = await response.Content.ReadAsStreamAsync();
        //    var result = await JsonSerializer.DeserializeAsync<T>(contentStream, Options);
        //    return result;
        //}

        private static bool IsNullableType(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
        }


        [AttributeUsage(AttributeTargets.Property)]
        //[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
        public class BasicAttrAttribute : Attribute
        {
        }

        public static T GetBasicAttr<T>(this T obj)
        {
          IEnumerable<PropertyInfo> InfoList = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                       .Where(p => p.GetCustomAttributes(typeof(BasicAttrAttribute), false).Count() == 1);

            T NewObjec = (T)Activator.CreateInstance<T>();
            //T NewObjec = new  default(T); // obj.GetType();

            Type t = NewObjec.GetType();

            foreach (PropertyInfo Info in InfoList)
            {
                object Value = Info.GetValue(obj, null);

                Type propertyType = Info.PropertyType;
                var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
                if (Value != null)
                {
                    Value = Convert.ChangeType(Value, targetType);
                }

                PropertyInfo PropertySource = t.GetProperty(Info.Name);

                PropertySource.SetValue(NewObjec, Value, null);
            }

            //object ret = prop != null ? prop.GetValue(obj, null) : null;

            return NewObjec;
        }

        public static T SetValueDefault<T>(this T Target, object Source)
        {
            Type tTarget = Target.GetType();
            Type tSource = Source.GetType();

            string[] PropertyCol = {
                "CoEmpresa", "CoUsuarioLogin", "CoEstReg", "FlSitReg", "FeCre", // Property to audity
                 "PageSize", "PageIndex", "RowsCount", // Property to pagination
                 "NoExtension" // Other
            };


            foreach (string NoProperty in PropertyCol)
            {
                PropertyInfo PropertyTarget = tTarget.GetProperty(NoProperty);
                PropertyInfo PropertySource = tSource.GetProperty(NoProperty);

                if (PropertyTarget != null && PropertySource != null)
                {
                    object Value = PropertySource.GetValue(Source, null);

                    Type propertyType = PropertyTarget.PropertyType;
                    var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
                    if (Value != null)
                    {
                        Value = Convert.ChangeType(Value, targetType);
                    }
                    PropertyTarget.SetValue(Target, Value, null);

                }

            }
            return Target;
        }


        //T GetInstance<T>() where T : new()
        public static T Mapper<T>(this object obj) //where T : new()
        {

            if (obj == null)
            {
                return (T) obj;
                //Assembly assem = typeof(T).Assembly;
                ////T instance = null System.DBNull.Value;
                ////T instance;

                //return obj.GetType().MakeByRefType();
            }

            Type t = obj.GetType();

           

            //return Activator.CreateInstance<T>();
           

            //return (T)new object { };


            IEnumerable<PropertyInfo> InfoList = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                         //.Where(p => p.GetCustomAttributes(typeof(BasicAttrAttribute), false).Count() == 1);

            T NewObjec = (T)Activator.CreateInstance<T>();
            //T NewObjec = new  default(T); // obj.GetType();

            Type t2 = NewObjec.GetType();

            foreach (PropertyInfo Info in InfoList)
            {
                object Value = Info.GetValue(obj, null);

                Type propertyType = Info.PropertyType;
                var targetType = IsNullableType(propertyType) ? Nullable.GetUnderlyingType(propertyType) : propertyType;
                if (Value != null)
                {
                    Value = Convert.ChangeType(Value, targetType);
                }

                PropertyInfo PropertySource = t2.GetProperty(Info.Name);

                PropertySource.SetValue(NewObjec, Value, null);
            }

            //object ret = prop != null ? prop.GetValue(obj, null) : null;

            return NewObjec;
        }


        public static T StateModel<T>(this T obj)
        {
            Type t = null;
            int? CoEstadoPagina = null;
            if (obj == null)
            {
                obj = (T)Activator.CreateInstance<T>();
                t = obj.GetType();
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
            }
            else
            {
                 t = obj.GetType();
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }
            PropertyInfo PropertyTarget = t.GetProperty("CoEstadoPagina");
            if (PropertyTarget !=null) {
                PropertyTarget.SetValue(obj, CoEstadoPagina, null);
            }
            return (T)obj;
        }

     
        public static T With<T>(this T item, Action<T> action)
        {
            action(item);
            return item;
        }


        //assign non-null properties AssignNotNullProperties
        public static T AssignNotNullProperties<T>(this T Origin, object Assign)
        {

            Type tOrigin = Origin.GetType();
            Type tAssign = Assign.GetType();

            IEnumerable<PropertyInfo> PropertyList = tAssign.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (PropertyInfo Property in PropertyList)
            {
                PropertyInfo PropertyOrigin = tOrigin.GetProperty(Property.Name);               

                if (PropertyOrigin != null)
                {
                    object ValueOrigin = PropertyOrigin.GetValue(Origin, null);
                    if (ValueOrigin == null)
                    {
                        object ValueAssign = Property.GetValue(Assign, null);
                        Type propertyAssignType = Property.PropertyType;
                        var AssignType = IsNullableType(propertyAssignType) ? Nullable.GetUnderlyingType(propertyAssignType) : propertyAssignType;
                        if (ValueAssign != null)
                        {
                            ValueAssign = Convert.ChangeType(ValueAssign, AssignType);
                            PropertyOrigin.SetValue(Origin, ValueAssign, null);
                        }
                       
                    }
                }

            }
            return Origin;
        }


    }
}