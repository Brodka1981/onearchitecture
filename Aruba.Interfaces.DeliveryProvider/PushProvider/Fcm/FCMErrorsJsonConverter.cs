using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace Aruba.Interfaces.DeliveryProvider.PushProvider
{
    public sealed class FCMErrorsJsonConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(FCMError);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue,
            Newtonsoft.Json.JsonSerializer serializer)
        {
            var result = new FCMError();
            JObject root = JObject.Load(reader);
            var error = root["error"];
                        
            result.Code = error["code"].Value<int>();
            result.Message = error["message"].Value<string>();
            result.Status = error["status"].Value<string>();

            var errorDetails = error["details"] as JArray;
            if (errorDetails != null)
            {                
                foreach (JObject errorDetail in errorDetails)
                {                    
                    var type = errorDetail["@type"]?.Value<string>();
                    if (string.IsNullOrEmpty(type))
                        continue;

                    switch (type)
                    {
                        case "type.googleapis.com/google.rpc.BadRequest":
                            var fields = 
                                serializer.Deserialize<FCMError_BadRequest_Fields[]>(
                                    errorDetail["fieldViolations"].CreateReader());

                            foreach (var field in fields)
                            {
                                result.InnerErrors.Add(field);
                            }
                            
                            break;

                        case "type.googleapis.com/google.firebase.fcm.v1.FcmError":                            
                            result.InnerErrors.Add(
                                new FCMError_Generic()
                                {
                                    ErrorCode = errorDetail["errorCode"].Value<string>()
                                });
                            break;
                    }
                }                
            }
            return result;
        }

        public override void WriteJson(JsonWriter writer, object value,
            Newtonsoft.Json.JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
