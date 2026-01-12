namespace Aruba.WebApi.Client
{
    public class AuthenticationHeader
    {
        private string _scheme { get; }
        private string _parameter { get; }


        public string Scheme { get { return _scheme; } }
        public string Parameter { get { return _parameter; } }


        public AuthenticationHeader(string scheme)
        {
            _scheme = scheme;
        }

        public AuthenticationHeader(string scheme, string parameter)
        {
            _scheme = scheme;
            _parameter = parameter;
        }
    }
}
