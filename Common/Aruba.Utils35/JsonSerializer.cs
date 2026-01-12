using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Text;

namespace Aruba
{
    public static class JsonSerializer
    {
        private static readonly JsonSerializerSettings serializerSettings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.Auto, MissingMemberHandling = MissingMemberHandling.Ignore };

        public static byte[] ObjectToBytes<T>(T obj)
        {
            return Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(obj, serializerSettings));
        }

        public static string ObjectToString<T>(T obj)
        {
            return JsonConvert.SerializeObject(obj, serializerSettings);
        }

        public static T BytesToObject<T>(byte[] bytes)
        {
            return JsonConvert.DeserializeObject<T>(Encoding.UTF8.GetString(bytes), serializerSettings);
        }

        public static T StringToObject<T>(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
#if DEBUG
                try
                {
                    return JsonConvert.DeserializeObject<T>(value, serializerSettings);
                }
                catch (System.Exception ex)
                {
                    try
                    {
                        System.Console.WriteLine(ex.ToString());
                    }
                    catch
                    { }                    
                    return default(T);
                }
#else
                try
                {
                    return JsonConvert.DeserializeObject<T>(value, serializerSettings);
                }
                catch
                {
                    return default(T);
                }
#endif
            }
            return default(T);
        }

        public static object StringToObject(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
#if DEBUG
                try
                {
                    return JsonConvert.DeserializeObject(value, serializerSettings);
                }
                catch (System.Exception ex)
                {
                    try
                    {
                        System.Console.WriteLine(ex.ToString());
                    }
                    catch
                    { }
                    return default(object);
                }
#else
                try
                {
                    return JsonConvert.DeserializeObject(value, serializerSettings);
                }
                catch
                {
                    return default(object);
                }
#endif
            }
            return default(object);
        }

        public static bool IsValidJson(string strInput)
        {
            strInput = strInput.Trim();
            if ((strInput.StartsWith("{") && strInput.EndsWith("}")) || //For object
                (strInput.StartsWith("[") && strInput.EndsWith("]"))) //For array
            {
                try
                {
                    var obj = JToken.Parse(strInput);
                    return true;
                }
                catch (JsonReaderException)
                {                    
                    return false;
                }
                catch (Exception)
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
    }
}