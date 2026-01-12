using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CBASEC_ServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;
using RM = Aruba.Business.ReadModel;
using NTF = Aruba.WebApi.Client.Notifications;
using Aruba.Interfaces.Helpers.KeyCloak;
using System.Configuration;
using Aruba.Interfaces.Helpers.CloudCMPService;
using Aruba.ServiceReferences.ExentricaSignUpService;
using System.IO;
using System.Net.Http;
using Aruba.Interfaces.Helpers.Classidra.ResponseModels;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Text;
using Aruba.Interfaces.Helpers.CloudCMPService.ResponseModels;
using System.Net;
using Aruba.Business.ReadModel;
using System.Net.Http.Headers;
using Aruba.Business.ReadModel.SDN;
using System.Security.Policy;

namespace Aruba.Workflow.Cloud
{
    public class OPCMPFolders : OperationBase<DTO.WFCMPFoldersParameter, bool, NullWorkflowOperationValidator<DTO.WFCMPFoldersParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCMPFolders(DTO.WFCMPFoldersParameter parameter) : base(parameter)
        {
        }

        public override void Run()
        {
            try
            {
                var access_token = CloudCMPServiceInterface.GetAccessTokenKeyCloak();
                if (access_token != null)
                {
                    string folderApiUrlBase = ConfigurationManager.AppSettings["CMP.BaseUrlApi.Folder"];
                    folderApiUrlBase = folderApiUrlBase + "folders/autorecharge";
                    string urlGetFolders = folderApiUrlBase + "?userId=" + Parameter.userId + "&api-version=1";
                    var result = GetFolders(urlGetFolders,access_token);

                    Result = result;

                }

            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AUTORECHARGE_API_FOLDER_INVALID, ex);
            }
        }
        public bool GetFolders(string urlGetFolders,string token)
        {
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("GET"), urlGetFolders))
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var response = httpClient.GetAsync(urlGetFolders).Result;
                    string respContext = response.Content.ReadAsStringAsync().Result;
                    if (response.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var resultObj = JsonConvert.DeserializeObject<JObject>(respContext);
                        return resultObj["hasSafeFolders"].ToBool();
                    }
                    else
                    {
                        throw new Exception($"statusCode {response.StatusCode}, msg:{respContext}");
                    }

                }
            }
        }

        public override void Reverse()
        {

        }
    }
}
