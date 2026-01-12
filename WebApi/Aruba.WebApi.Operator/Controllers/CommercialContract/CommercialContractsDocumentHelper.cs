using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ReadModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class CommercialContractsDocumentHelper
    {

        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;

        private CommercialContractsDocumentHelper(TECHNO_COMM_ReadModelInterface technoCommReadModelInterface)
        {
            this.technoCommReadModelInterface = technoCommReadModelInterface;
          
        }

         static public CommercialContractsDocumentHelper Create(UserContext userContext)
        {
            return new CommercialContractsDocumentHelper(new TECHNO_COMM_ReadModelInterface(userContext));
        }

        public CommercialContractDocument GetDocument(string  index)
        {
            var accessToken = GetAccessTokenAsync();
            var docInfos = GetDocumentsIndex(accessToken, index);
            var document = DownloadDocument(accessToken, docInfos);
            return document;
        }

        private string GetIndexes(int docType)
        {
            //TODO ADD INDEXES TO CONFIG IN ONE AREA
            switch (docType)
            {
                case 0:
                    return "SPAITLISCON,SPAENLISCON";
                case 1:
                    return "COL_1IT,COL_1EN,WP_03IT,WP_02IT,WP_01IT,WP_04IT";
                default:
                    return "4ITSLA,35IT";
            }
        }

        private string GetAccessTokenAsync()
        {
            
            var tokenEndpoint = ConfigurationManager.AppSettings["C4CDocDownload.TokenEndpoint"]; 
            var clientId = ConfigurationManager.AppSettings["C4CDocDownload.ClientId"];
            var clientSecret = ConfigurationManager.AppSettings["C4CDocDownload.ClientSecret"];


            using (var client = new HttpClient())
            {

                var parameters = new Dictionary<string, string>
                {
                    { "grant_type", "client_credentials" }
                };

                var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
                {
                    Content = new FormUrlEncodedContent(parameters)
                };

                string credentials = $"{clientId}:{clientSecret}";
                string base64Credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

                // Set the Authorization header
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", base64Credentials);

                var response = client.SendAsync(request).Result;
                response.EnsureSuccessStatusCode();

                var jsonResponse = response.Content.ReadAsStringAsync().Result;
                var tokenResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<TokenResponse>(jsonResponse);

                return tokenResponse.access_token;
            }
        }


        private DocInfo GetDocumentsIndex(string accessToken, string docList)
        {
            var result = new DocInfo();
            var apiUrl = string.Format(ConfigurationManager.AppSettings["C4CDocDownload.IndexEndpoint"], docList); 

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                var response = client.GetAsync(apiUrl).Result;
                response.EnsureSuccessStatusCode();
                var res = response.Content.ReadAsStringAsync().Result;
                result = GetDocumentsList(res);
            }
            return result;
        }

        private DocInfo GetDocumentsList(string index)
        {
            var result = new DocInfo();
            var splitInfo = index.Split(':');
            if (splitInfo.Length >= 2)
            {
                result.FileName = splitInfo[0];
                result.FileId = splitInfo[1];
            }
            return result;
        }

        private CommercialContractDocument DownloadDocument(string accessToken, DocInfo document)
        {
            var result = new CommercialContractDocument();
            string apiUrl = ConfigurationManager.AppSettings["C4CDocDownload.DownloadEndpoint"].Replace("&amp;","&");
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                result.FileName = document.FileName;
                var response = httpClient.GetAsync(string.Format(apiUrl, document.FileName, document.FileId)).Result;
                response.EnsureSuccessStatusCode();
                result.Data = response.Content.ReadAsByteArrayAsync().Result;
            }
            return result;
        }

        public List<CommercialContractWelcomePacks> GetWelcomePacks(int contractId)
        {
            List<CommercialContractWelcomePacks> welcomePacks = technoCommReadModelInterface.GetCommercialContractWelcomePacks(contractId);
            return welcomePacks;
        }
    }
}