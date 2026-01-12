using Aruba.Business.ReadModel.TECHNORAIL.DedicatedServers;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using APIReqModels = Aruba.Interfaces.Helpers.Classidra.RequestModels;

namespace Aruba.Interfaces.Helpers.Classidra
{
    public class ClassidraAPIBoxStorage : ClassidraAPIBase
    {
        private string _baseBoxStorageURL;
        private const string FAMILY_IDENTIFIER = "ServerDedicati";
        private const string API_VERSION = "1";

        public ClassidraAPIBoxStorage() : base("BoxStorage") 
        {
            _baseBoxStorageURL = $"/boxstorage/v{API_VERSION}/companies/Aruba/families/{FAMILY_IDENTIFIER}/";
        }

        #region GET

        public ResponseModels.ClassidraAPIResponse IsAlive(APIReqModels.BoxStorage.CreateBoxStorage boxStorageInfo)
        {
            ResponseModels.ClassidraAPIResponse result = new ResponseModels.ClassidraAPIResponse();

            return result;
        }

        public ResponseModels.ClassidraAPIResponse CheckEndpointsConnection(APIReqModels.BoxStorage.CreateBoxStorage boxStorageInfo)
        {
            ResponseModels.ClassidraAPIResponse result = new ResponseModels.ClassidraAPIResponse();

            return result;
        }

        #endregion


        #region POST

        public ResponseModels.ClassidraAPIResponse Create(APIReqModels.BoxStorage.CreateBoxStorage boxStorageInfo) 
        {
            string requestURL = $"{_baseBoxStorageURL}Create/v1";

            List<APIReqModels.ClassidraAPICustomHeader> customHeaders = new List<APIReqModels.ClassidraAPICustomHeader>();

            var result = CallApiPost(requestURL, boxStorageInfo, customHeaders);

            return result;
        }

        public ResponseModels.ClassidraAPIResponse Renew(APIReqModels.BoxStorage.RenewBoxStorage boxStorageInfo) 
        {
            string requestURL = $"{_baseBoxStorageURL}Renew/v1";

            List<APIReqModels.ClassidraAPICustomHeader> customHeaders = new List<APIReqModels.ClassidraAPICustomHeader>();

            var result = CallApiPost(requestURL, boxStorageInfo, customHeaders);

            return result;
        }

        public ResponseModels.ClassidraAPIResponse Upgrade(APIReqModels.BoxStorage.UpgradeBoxStorage boxStorageInfo) 
        {
            string requestURL = $"{_baseBoxStorageURL}Upgrade/v1";

            List<APIReqModels.ClassidraAPICustomHeader> customHeaders = new List<APIReqModels.ClassidraAPICustomHeader>();

            var result = CallApiPost(requestURL, boxStorageInfo, customHeaders);

            return result;

        }

        public ResponseModels.ClassidraAPIResponse RenewWithUpgrade(APIReqModels.BoxStorage.RenewUpgradeBoxStorage boxStorageInfo) 
        {
            string requestURL = $"{_baseBoxStorageURL}RenewWithUpgrade/v1";

            List<APIReqModels.ClassidraAPICustomHeader> customHeaders = new List<APIReqModels.ClassidraAPICustomHeader>();

            var result = CallApiPost(requestURL, boxStorageInfo, customHeaders);

            return result;

        }

        #endregion

        #region DELETE

        public ResponseModels.ClassidraAPIResponse RevokeSmartStorage(string serviceName, string login)
        {
            string requestURL = $"{_baseBoxStorageURL}intranet/Revoke/v1";

            List<APIReqModels.ClassidraAPICustomHeader> customHeaders = new List<APIReqModels.ClassidraAPICustomHeader>();

            object objReq = new BoxStorageRevokeInfo() { Login = login, NomeServizio = serviceName };
            string strReq = JsonConvert.SerializeObject(objReq);


            var result  = CallApiDelete(requestURL, strReq, customHeaders);


            return result;

        }

        #endregion
    }
}
