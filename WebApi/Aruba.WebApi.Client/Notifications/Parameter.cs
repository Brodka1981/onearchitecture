using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;


namespace Aruba.WebApi.Client.Notifications
{
    public class Parameter
    {
        public string ParameterName { get; set; }
        public string ParameterValue { get; set; }


        public Parameter(string parameterName, string parameterValue)
        {
            ParameterName = parameterName;
            ParameterValue = parameterValue;
        }

        public Parameter(string parameterName, object parameterValue)
        {
            ParameterName = parameterName;
            ParameterValue = JsonConvert.SerializeObject(parameterValue).Trim('\"');
        }

        public Parameter(string arrayParameterName, ICollection arrayParameterValue)
        {
            ParameterName = arrayParameterName;
            ParameterValue = JToken.FromObject(arrayParameterValue, new ArrayParameterSerializer()).ToString();
        }
    }

    #region Internal Serializer

    internal class ArrayParameterConverter : Newtonsoft.Json.JsonConverter
    {
        public override bool CanRead { get { return false; } }

        public override bool CanConvert(Type objectType)
        {
            return true;
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }

        public override void WriteJson(JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer)
        {
            var array = JArray.FromObject(value);

            writer.WriteStartArray();
            foreach (JObject item in array.Children())
            {
                writer.WriteStartObject();
                foreach (var prop in item.Properties())
                {
                    writer.WritePropertyName(prop.Name);
                    var pValue = prop.Value.ToObject<object>();
                    if (pValue is string)
                    {
                        writer.WriteValue(pValue);
                    }
                    else
                    {
                        var sValue = JsonConvert.SerializeObject(pValue).Trim('\"');
                        writer.WriteValue(sValue);
                    }
                }
                writer.WriteEndObject();
            }
            writer.WriteEndArray();
        }
    }

    internal class ArrayParameterSerializer : Newtonsoft.Json.JsonSerializer
    {
        public ArrayParameterSerializer()
        {
            Converters.Add(new ArrayParameterConverter());
        }
    }

    #endregion
}
