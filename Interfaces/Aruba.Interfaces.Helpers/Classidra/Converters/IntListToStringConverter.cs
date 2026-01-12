using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Aruba.Interfaces.Helpers.Classidra.Converters
{
    public class IntListToStringConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(int);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                var strValues = (string)reader.Value;
                strValues = strValues.Replace("[", "").Replace("]", "");
                var values = strValues.Split(',').Select(x => Convert.ToInt32(x)).ToList();
                return values;
            }

            throw new JsonSerializationException($"Unexpected token type: {reader.TokenType}");
        }

        public override void WriteJson(JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer)
        {
            List<int> newValue = value as List<int>;

            if (newValue != null)
            {
                string strValue = string.Join(",", newValue.Select(x => x.ToString()).ToList());

                writer.WriteValue($"[{strValue}]");
            }
            else
            {
                throw new JsonSerializationException($"Unexpected value type: {value.GetType()}");
            }
        }
    }
}
