using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Threading;

namespace Aruba.Interfaces.Helpers.CloudCMPService
{
    public class CloudCMPServiceInterface
    {
        public CloudCMPServiceInterface() { }  

        public static string GetAccessTokenKeyCloak()
        {
            string keyCloakApiUrlBase = ConfigurationManager.AppSettings["CMP.KeyCloak.ApiBaseUrl"];
            string keyCloakClientId = ConfigurationManager.AppSettings["CMP.KeyCloak.ClientId"];
            string keyCloakClientSecret = ConfigurationManager.AppSettings["CMP.KeyCloak.ClientSecret"];
            KeyCloakInterface keyCloakInterface = new KeyCloakInterface(keyCloakApiUrlBase, keyCloakClientId, keyCloakClientSecret);
            return keyCloakInterface.GetAccessToken();
        }
    }
}