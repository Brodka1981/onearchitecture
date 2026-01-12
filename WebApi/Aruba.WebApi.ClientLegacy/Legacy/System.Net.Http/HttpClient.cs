using Aruba;
using System.Text;


namespace System.Net.Http
{
    /// <summary>
    /// Legacy HttpClient. It allows to reuse same "WebApiCaller.cs" file (non-Legacy) of "Aruba.WebApi.CLient" library.
    /// </summary>
    internal class HttpClient : IDisposable
    {
        private WebClientEx _client;

        public Uri BaseAddress
        {
            get { return new Uri(_client.BaseAddress); }
            set { _client.BaseAddress = value.OriginalString; }
        }
        public WebHeaderCollection DefaultRequestHeaders { get { return _client.Headers; } }
        public TimeSpan Timeout
        {
            get
            {
                if (_client.TimeoutSec.HasValue)
                    return TimeSpan.FromSeconds(_client.TimeoutSec.Value);
                return TimeSpan.Zero;
            }
            set { _client.TimeoutSec = TimeSpan.Zero.Equals(value) ? (int?)null : Convert.ToInt32(value.TotalSeconds); }
        }


        public HttpClient()
        {
            _client = new WebClientEx();
            _client.Encoding = Encoding.UTF8;
        }

        public void Dispose()
        {
            _client.Dispose();
        }




        public Task<HttpResponseMessage> GetAsync(string requestUri)
        {
            var responseString = _client.DownloadString(requestUri);
            var responseMessage = new HttpResponseMessage(new HttpContent(responseString));
            return new Task<HttpResponseMessage>(responseMessage);
        }

        public Task<HttpResponseMessage> PostAsJsonAsync<T>(string requestUri, T value)
        {
            return UploadData<T>(requestUri, "POST", value);
        }

        public Task<HttpResponseMessage> PutAsJsonAsync<T>(string requestUri, T value)
        {
            return UploadData<T>(requestUri, "PUT", value);
        }

        public Task<HttpResponseMessage> DeleteAsync(string requestUri)
        {
            return UploadData(requestUri, "DELETE", string.Empty);
        }


        private Task<HttpResponseMessage> UploadData<T>(string requestUri, string httpMethod, T value)
        {

            var postDataBytes = JsonSerializer.ObjectToBytes(value);

            var responseBytes = _client.UploadData(requestUri, httpMethod, postDataBytes);

            var responseString = Encoding.ASCII.GetString(responseBytes);

            var responseMessage = new HttpResponseMessage(new HttpContent(responseString));

            return new Task<HttpResponseMessage>(responseMessage);
        }


        private class WebClientEx : WebClient
        {
            public int? TimeoutSec { get; set; }

            public WebClientEx()
                : base()
            {

            }

            public WebClientEx(int? timeOutSec) : base()
            {
                TimeoutSec = timeOutSec;
            }

            protected override WebRequest GetWebRequest(Uri uri)
            {
                WebRequest w = base.GetWebRequest(uri);
                if (TimeoutSec.HasValue)
                    w.Timeout = TimeoutSec.Value * 1000;
                return w;
            }
        }

        internal class Task<TResult>
        {
            public TResult Result { get; private set; }
            public Task(TResult result)
            {
                Result = result;

            }
        }

        internal class HttpResponseMessage
        {
            public HttpContent Content { get; set; }

            public HttpResponseMessage(HttpContent content)
            {
                Content = content;
            }

            public HttpResponseMessage EnsureSuccessStatusCode()
            {
                return this;
            }
        }

        internal class HttpContent
        {
            private string _response;

            public HttpContent(string response)
            {
                _response = response;
            }

            public Task<T> ReadAsAsync<T>()
            {
                var result = JsonSerializer.StringToObject<T>(_response);
                return new Task<T>(result);
            }
        }
    }
}
