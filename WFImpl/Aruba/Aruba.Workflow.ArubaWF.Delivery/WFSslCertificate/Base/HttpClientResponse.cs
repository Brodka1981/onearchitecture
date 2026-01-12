using System.Collections.Generic;
using System;
using System.Linq;

namespace HttClientBase
{
    public class HttpClientResponse<TOut>
    {
        public HttpClientResponse()
        {
            Headers = new Dictionary<string, string>();
        }

        public TOut Content { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string CallBackUrl { get; set; }

        public override string ToString()
        {
            return string.Concat("Content:", Content,
                Environment.NewLine,
                "Headers:", string.Join(Environment.NewLine, Headers.Select(x => string.Format("{0}={1}", x.Key, x.Value))));
        }
    }
}
