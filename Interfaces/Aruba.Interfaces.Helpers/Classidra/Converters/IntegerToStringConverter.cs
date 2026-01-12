using Newtonsoft.Json;
using System;

namespace Aruba.Interfaces.Helpers.Classidra.Converters
{
    public class IntegerToStringConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(int);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.String)
            {
                return Convert.ToInt32(reader.Value);
            }

            throw new JsonSerializationException($"Unexpected token type: {reader.TokenType}");
        }

        public override void WriteJson(JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer)
        {
            int intValue;
            if (int.TryParse(value.ToString(), out intValue))
            {
                writer.WriteValue(intValue.ToString());
            }
            else
            {
                throw new JsonSerializationException($"Unexpected value type: {value.GetType()}");
            }
        }
    }
}
