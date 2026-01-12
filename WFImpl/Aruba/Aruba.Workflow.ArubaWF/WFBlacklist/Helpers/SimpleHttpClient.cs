using System.Net.Http;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.WFBlacklist.Helpers
{
    public class SimpleHttpClient
    {
        SimpleHttpClient() { }

        public static SimpleHttpClient Create()
        {
            return new SimpleHttpClient();
        }

        public async Task<string> Get(string url)
        {
            using (HttpClient client = new HttpClient())
            using (HttpResponseMessage response = await client.GetAsync(url))
            using (HttpContent content = response.Content)
            {
               return await content.ReadAsStringAsync();
            }
        }

        public async Task<T> Get<T>(string url)
        {
            using (HttpClient client = new HttpClient())
            using (HttpResponseMessage response = await client.GetAsync(url))
            using (HttpContent content = response.Content)
            {
                var rawString = await content.ReadAsStringAsync();
                return JsonSerializer.StringToObject<T>(rawString);
            }
        }
    }
}
