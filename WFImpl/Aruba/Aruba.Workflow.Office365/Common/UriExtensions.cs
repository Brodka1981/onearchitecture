using System;

namespace Aruba.Workflow.Office365.Provisioning.PartnerCenterSDK
{
    public static class UriExtensions
    {
        public static Uri ToUri(this string uriStrRep, string path = "")
        {
            return new UriBuilder(uriStrRep)
            {
                Path = path
            }.Uri;
        }

        public static string ToRootHttpUriString(this Uri uri)
        {
            if (!uri.IsHttp())
            {
                throw new InvalidOperationException($"No http uri specified: {uri}.");
            }

            return uri.Scheme + "://" + uri.Authority;
        }

        private static bool IsHttp(this Uri uri) 
            => uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
    }
}
