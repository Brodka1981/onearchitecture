using Aruba.Business.ReadModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.ReadModel
{
    public class KEYCLOACK_ReadModelInterface
    {
        public string GetAccessToken(string clientID, string username, string actor, string grantType = "password", string scope = "openid")
        {
            HttpResponseMessage keycloackResponse = PostGetAccessToken(clientID, username, actor, grantType, scope);

            var keycloackResponseObj = JsonConvert.DeserializeObject<JObject>(keycloackResponse.Content.ReadAsStringAsync().GetAwaiter().GetResult());
            string accessToken;
            try
            {
                if (keycloackResponse.IsSuccessStatusCode && keycloackResponseObj["error"] == null)
                {
                    var tokenResponse = keycloackResponse.Content.ReadAsAsync<GetTokenResponse>().GetAwaiter().GetResult();
                    accessToken = tokenResponse.AccessToken;
                }
                else
                {
                    throw new HttpRequestException(keycloackResponseObj.ToString());
                }
            }
            catch (HttpRequestException e)
            {
                throw new HttpRequestException("Error durring PostGetAccessToken." + Environment.NewLine + "Body message: " + e.Message);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }

            return accessToken;
        }

        private static HttpResponseMessage PostGetAccessToken(string clientID, string username, string actor, string grantType, string scope)
        {
            HttpResponseMessage keycloackResponse = new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest);

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Accept.Clear();
                httpClient.DefaultRequestHeaders.Clear();
                httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var isActorUserCrypted = ConfigurationManager.AppSettings["Keycloak.Actor.User.IsCrypted"].ToBool(true);
                var actorUser = ConfigurationManager.AppSettings["Keycloak.Actor.User"];
                var isActorPwdCrypted = ConfigurationManager.AppSettings["Keycloak.Actor.Password.IsCrypted"].ToBool(true);
                var actorPwd = ConfigurationManager.AppSettings["Keycloak.Actor.Password"];

                var urlEncodedContent = new FormUrlEncodedContent(new Dictionary<string, string>() {
                    {"grant_type", grantType},
                    {"client_id", clientID},
                    {"client_secret", ConfigurationManager.AppSettings["Keycloak.Client.Secret"]},
                    {"username", username},
                    {"actor_user", isActorUserCrypted? actorUser.Decrypt() : actorUser},
                    {"actor_pwd", isActorPwdCrypted? actorPwd.Decrypt() : actorPwd},
                    {"scope", scope},
                    {"actor", actor}
                });

                string keycloakRequestUrl = ConfigurationManager.AppSettings["Keycloak.RequestUrl"];
                keycloackResponse = httpClient.PostAsync(keycloakRequestUrl, urlEncodedContent).GetAwaiter().GetResult();


            }

            return keycloackResponse;
        }
    }
}
