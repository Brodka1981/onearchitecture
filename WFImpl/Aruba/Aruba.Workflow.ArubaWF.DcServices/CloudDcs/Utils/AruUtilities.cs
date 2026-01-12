using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.NV3;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using NTF = Aruba.WebApi.Client.Notifications;

namespace Aruba.Workflow.ArubaWF.DcServices.CloudDcs
{
    public class AruUtilities
    {
        CUST_ReadModelInterface _custReadModelInterface;
        TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;
        TECHNO_SERV_ModelInterface _technoServModelInterface;

        private NotificationApiClient _notificationApiClient;
        public AruUtilities(CUST_ReadModelInterface custReadModelInterface, TECHNO_CLOUD_ModelInterface technoCloudModelInterface, TECHNO_SERV_ModelInterface technoServModelInterface, NotificationApiClient notificationApiClient)
        {
            _custReadModelInterface = custReadModelInterface;
            _technoCloudModelInterface = technoCloudModelInterface;
            _technoServModelInterface = technoServModelInterface;
            _notificationApiClient = notificationApiClient;
        }

        public AnagraficaExtended GetAnagrafica(int CustomerID)
        {
            //var custReadModelInterface = new CUST_ReadModelInterface(UserContext);
            var anagraphicData = _custReadModelInterface.GetAnagraficaExtendedByIDAnagrafica(CustomerID);
            if (anagraphicData == null || anagraphicData.Anagrafica == null)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CUSTOMERID_NOT_FOUND.AddPar(CustomerID));
            }

            return anagraphicData;
        }

        public CloudUser Create(CloudComputingServiceType type, string login, decimal? thresholdCredit,
string language, int? profile, string resellerName, string resellerTag, string currency, int? companyID, int? parentCompanyID)
        {
            switch (type)
            {
                case CloudComputingServiceType.User:
                    if (!companyID.HasValue)
                        throw new Exception("Order does not have a CompanyID, User creation failed");

                    return _technoCloudModelInterface.CreateCloudUser(login, thresholdCredit, language, currency, companyID.Value, profile);

                //case CloudComputingServiceType.Reseller:
                //    if (!parentCompanyID.HasValue)
                //        throw new Exception("Order does not have a ParentCompanyID, Reseller creation failed");

                //    int resellerPricelistID = _technoCloudModelInterface.GetDefaultPricelistID(parentCompanyID.Value, currency);

                //    return _technoCloudModelInterface.CreateCloudReseller(resellerName, resellerTag, thresholdCredit, login, resellerPricelistID, parentCompanyID.Value);
                default: throw new Exception("Order does not have a CompanyID, User creation failed");

            }
            //return null;
        }

        public int InsertLog(string login)
        {
            return _technoServModelInterface.MyDatacenter_AddMigrationLog(login);
        }

        public void UpdateLog(int id,string login, bool? success, string error, string note, string username)
        {
            _technoServModelInterface.MyDatacenter_UpdateMigrationLog(id,login, success,error,note,username);
        }

        public void UpdateCloudDcsUsername(int idLogin, string cloudComputingUsername)
        {

            _technoServModelInterface.MyDatacenterUpdateServicesCloudDcsUsernameByServiceType(DTO.Enums.MyDatacenterModuleType.Firewall, idLogin, cloudComputingUsername);
            _technoServModelInterface.MyDatacenterUpdateServicesCloudDcsUsernameByServiceType(DTO.Enums.MyDatacenterModuleType.Server, idLogin, cloudComputingUsername);
            _technoServModelInterface.MyDatacenterUpdateServicesCloudDcsUsernameByServiceType(DTO.Enums.MyDatacenterModuleType.Switch, idLogin, cloudComputingUsername);
            _technoServModelInterface.MyDatacenterUpdateServicesCloudDcsUsernameByServiceType(DTO.Enums.MyDatacenterModuleType.BoxStorage, idLogin, cloudComputingUsername);
             
        }

        public void IncrementNumRetry(int Id)
        {
            _technoServModelInterface.MydatacenterIncrementNumRetryARUActivation(Id);
        }


         
    }
}
