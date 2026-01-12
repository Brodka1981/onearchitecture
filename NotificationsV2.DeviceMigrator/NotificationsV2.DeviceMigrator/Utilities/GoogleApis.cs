using NotificationsV2.DeviceMigrator.Entities;
using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace NotificationsV2.DeviceMigrator.Utilities
{
    public class GoogleApis
    {
        public static GoogleBacthImportResponse BatchImport(string[] apns_tokens)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://iid.googleapis.com/");

                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"key={Configurations.FCM_AuthToken}");

                var request = new GoogleBacthImportRequest
                {
                    application = Configurations.FCM_ApplicationName,
                    sandbox = false,
                    apns_tokens = apns_tokens
                };
                var response = client.PostAsJsonAsync("iid/v1:batchImport", request).Result;
                response.EnsureSuccessStatusCode();
                var result = response.Content.ReadAsAsync<GoogleBacthImportResponse>().Result;

                return result;
            }
        }
    }
}
