// -----------------------------------------------------------------------
// <copyright file="AuthenticationResponse.cs" company="Microsoft">
//     Copyright (c) Microsoft Corporation. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using Newtonsoft.Json;

namespace Aruba.Interfaces.Office365.Models
{
    /// <summary>
    /// Represents a response for the authentication system.
    /// </summary>
    internal sealed class AuthenticationResponse
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("created_on")]
        public long CreatedOn { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_codes")]
        public string[] ErrorCodes { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("expires_in")]
        public long ExpiresIn { get; set; }

        [JsonProperty("expires_on")]
        public long ExpiresOn { get; set; }

        [JsonProperty("id_token")]
        public string IdTokenString { get; set; }

        [JsonProperty("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonProperty("resource")]
        public string Resource { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }
    }
}