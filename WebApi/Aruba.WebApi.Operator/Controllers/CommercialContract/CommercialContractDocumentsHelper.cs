using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;


namespace Aruba.WebApi.Operator.Controllers.CommercialContract
{
    public class DocumentsHelper
    {

        public CommercialContractClientAreaDocument GetDocuments(int doctype)
        {
            var result = new CommercialContractClientAreaDocument();
            var accessToken =  GetAccessTokenAsync();
            var docInfos =  GetDocumentsIndex(accessToken, "4ITSLA,35IT"); //TODO add parameters in ONECART config
            var documents =  DownloadDocuments(accessToken, docInfos);
            result.Data = documents;
            return result;
        }

        private  string GetAccessTokenAsync()
        {
            //TODO ADD TO CONFIG!!
            var tokenEndpoint = "https://oauthasservices-nonwceambp.eu3.hana.ondemand.com/oauth2/api/v1/token";
            var clientId = "cmisc4c";
            var clientSecret = "0bc18075-a527-4ba6-95ec-7b37cd524e18";


            using (var client = new HttpClient())
            {
                var parameters = new Dictionary<string, string>
                {
                    { "grant_type", "client_credentials" },
                    { "client_id", clientId },
                    { "client_secret", clientSecret },
                };

                var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
                {
                    Content = new FormUrlEncodedContent(parameters)
                };

                var response =  client.SendAsync(request).Result;
                response.EnsureSuccessStatusCode();

                var jsonResponse =  response.Content.ReadAsStringAsync().Result;
                var tokenResponse = Newtonsoft.Json.JsonConvert.DeserializeObject<TokenResponse>(jsonResponse);

                return tokenResponse.AccessToken;
            }
        }


        private List<DocInfo> GetDocumentsIndex(string accessToken, string docList)
        {
            var result = new List<DocInfo>();
            var apiUrl = string.Format("https://docservicenonwceambp.eu3.hana.ondemand.com/aruba-docservice/pdfServlet?indici={0}", docList); //TODO ADD TO CONFIG

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                var response = client.GetAsync(apiUrl).Result;
                response.EnsureSuccessStatusCode();
                var res =  response.Content.ReadAsStringAsync().Result;
                result = GetDocumentsList(res);
            }
            return result;
        }

        private List<DocInfo> GetDocumentsList(string index)
        {
            var result = new List<DocInfo>();
            var docList = index.Split('|');
            foreach (var doc in docList)
            {
                var docInfo = new DocInfo();
                var splitInfo = doc.Split(':');
                if (splitInfo.Length >= 2)
                {
                    docInfo.FileName = splitInfo[0];
                    docInfo.FileId = splitInfo[1];
                    result.Add(docInfo);
                }
            }
            return result;
        }

        private List<DocData> DownloadDocuments(string accessToken,List<DocInfo> documents)
        {
            var result = new List<DocData>();
            string apiUrl = "https://docservicenonwceambp.eu3.hana.ondemand.com/aruba-docservice/downloadPdf?fileName={0}&objectId={1}";//TODO ADD TO CONFIG
           
            foreach(var req in documents)
            {
                var data = new DocData();
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                    data.FileName = req.FileName;
                    var response =  httpClient.GetAsync(string.Format(apiUrl,req.FileName,req.FileId)).Result;
                    response.EnsureSuccessStatusCode();
                    data.Data =  response.Content.ReadAsByteArrayAsync().Result;
                    result.Add(data);
                   
                }
                 
                
            }

            return result;

            
        }
    }
    
  
}