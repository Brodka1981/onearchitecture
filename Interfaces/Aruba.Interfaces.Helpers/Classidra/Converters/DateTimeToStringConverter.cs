using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers.Classidra.Converters
{
    public class DateTimeToStringConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(DateTime);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, Newtonsoft.Json.JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            else if (reader.TokenType == JsonToken.String)
            {
                DateTime result;
                if (DateTime.TryParse((string)reader.Value, out result))
                {
                    return result;
                }
            }
            else if (reader.TokenType == JsonToken.Date)
            {
                return reader.Value;
            }

            throw new JsonSerializationException($"Unexpected token type or invalid DateTime format. Token: {reader.TokenType}, Value: {reader.Value}");
        }

        public override void WriteJson(JsonWriter writer, object value, Newtonsoft.Json.JsonSerializer serializer)
        {
            DateTime dateValue;

            if(value.GetType() == typeof(DateTime))
            {
                dateValue = (DateTime)value;
                string formattedDateTime = dateValue.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                writer.WriteValue(formattedDateTime);
            }
            else
            {
                throw new JsonSerializationException($"Unexpected object type. Expected DateTime, got {value.GetType()}");
            }

        }
    }
}
