using Newtonsoft.Json;
using System.Configuration;
using System.Net;

namespace Aruba
{
    public class GeoLocalizationHelper
    {
        public static GetGeolocationFromIPResponse GetGeolocationFromIP(string ipAddress)
        {
            var baseUrl = ConfigurationManager.AppSettings.Get("GeoLocalizatorIPBaseUrl");
            var url = string.Format("{0}/{1}", baseUrl, ipAddress);

            using (WebClient webClient = new WebClient())
            {
                var jsonString = webClient.DownloadString(url);
                if (!string.IsNullOrEmpty(jsonString))
                {
                    return JsonConvert.DeserializeObject<GetGeolocationFromIPResponse>(jsonString);
                }
            }

            return null;

            //HttpClient client = new HttpClient();
            //var response = client.GetAsync(url).Result;

            //if (response != null)
            //{
            //    var jsonString = response.Content.ReadAsStringAsync().Result;
            //    return JsonConvert.DeserializeObject<GetGeolocationFromIPResponse>(jsonString);
            //}


        }
    }

    public class GetGeolocationFromIPResponse
    {
        [JsonProperty("asn")]
        public string Asn { get; set; }
        [JsonProperty("city")]
        public string City { get; set; }
        [JsonProperty("country")]
        public string Country { get; set; }
        [JsonProperty("country_code")]
        public string CountryCode { get; set; }
        [JsonProperty("org")]
        public string Org { get; set; }
    }

}
