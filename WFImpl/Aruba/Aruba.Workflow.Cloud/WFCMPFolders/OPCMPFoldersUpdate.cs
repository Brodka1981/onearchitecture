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
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.CONNECTIVITY.Egon;
using Aruba.ServiceReferences.WsAdminService;

namespace Aruba.Workflow.Cloud
{
    public class OPCMPFoldersUpdate : OperationBase<DTO.WFCMPFoldersParameter, bool, NullWorkflowOperationValidator<DTO.WFCMPFoldersParameter>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCMPFoldersUpdate(DTO.WFCMPFoldersParameter parameter) : base(parameter)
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
                    string urlGetFolders = folderApiUrlBase + "?api-version=1" ;
                    var result = PutFolders(urlGetFolders,access_token, Parameter.userId);

                    Result = result;

                }

            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_AUTORECHARGE_API_FOLDER_INVALID, ex);
            }
        }
        public bool PutFolders(string urlPutFolders,string token,string userId)
        {
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("PUT"), urlPutFolders))
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                    var parInternal = new WFCMPFoldersParameter()
                    {
                        userId = userId
                    };

                    var json = JsonConvert.SerializeObject(parInternal);
                    var data = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = httpClient.PutAsync(urlPutFolders, data).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        return true;
                    }
                    else
                    {
                        throw new Exception($"statusCode {response.StatusCode}");
                    }
                }
            }
        }

        public override void Reverse()
        {

        }
    }
}
