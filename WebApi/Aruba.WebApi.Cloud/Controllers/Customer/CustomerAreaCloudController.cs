using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Helpers.CloudCMPService;
using Aruba.Interfaces.Helpers.KeyCloak;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.WebApi.Cloud.Controllers.Customer
{
    public class CustomerAreaCloudController : ApiControllerBase
    {
        public ApiResponse<ReadModel.CustomerCloudDetails> GetCloudDetails()
        {
            ApiResponse<ReadModel.CustomerCloudDetails> response = new ApiResponse<ReadModel.CustomerCloudDetails>()
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetCustomerCloudDetails(UserContext.UserName, UserContext.IDAnagraficaTechnorail.Value).GetAwaiter().GetResult();
                response.Success = true;
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.CustomerCloudDetails>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_GET_CLOUD_DETAILS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<PaginatedResult<ReadModel.ExtractCustomer>> GetExtractedCustomersForServices(string serviceType, int? vMMServerTypeID, int? clustersGroupID,
            int? vMMServerID, int? hostID, int? dataCenterID, DateTime? creationDate, int? cell, int? regionID, int skip, int take)
        {
            var response = new ApiResponse<PaginatedResult<ReadModel.ExtractCustomer>>() { Success = false };
            try
            {
                using (var _adminMasterClient = new ServiceManager().GetWsAdminMasterClient())
                {
                    var wsResult = _adminMasterClient.GetCustomersForServices(new ServiceReferences.WsAdminMaster.GetCustomersForServicesRequest()
                    {
                        Cell = cell,
                        ClustersGroupID = clustersGroupID,
                        CreationDate = creationDate,
                        DataCenterID = dataCenterID,
                        HostID = hostID,
                        Pagination = new ServiceReferences.WsAdminMaster.Pagination1()
                        {
                            Skip = skip,
                            Take = take
                        },
                        RegionID = regionID,
                        ServiceType = serviceType,
                        VMMServerID = vMMServerID,
                        VMMServerTypeID = vMMServerTypeID
                    });

                    if (!wsResult.Success)
                        throw new Exception(wsResult.ExceptionInfo._message);

                    var technorailReadModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                    response.Success = true;

                    List<KeyValuePair<int, string>> emails = Enumerable.Empty<KeyValuePair<int, string>>().ToList();
                    if (wsResult.Value.Items.Length != 0)
                    {
                        var uIds_xml = "<Ids>" + wsResult.Value.Items.Select(u => "<Id>" + u.UserID.ToString() + "</Id>").Aggregate((f, b) => f + b) + "</Ids>";
                        emails = technorailReadModel.GetBusinessEmailsByUserIds(uIds_xml);
                    }

                    response.Body = new PaginatedResult<ReadModel.ExtractCustomer>()
                    {
                        Items = wsResult.Value.Items.Select(u => new ReadModel.ExtractCustomer()
                        {
                            Company = u.Company,
                            CompanyRef = u.CompanyRef,
                            Datacenter = u.Datacenter,
                            Region = u.Region,
                            ServiceDescription = u.ServiceDescription,
                            ServiceType = u.ServiceType,
                            UserID = u.UserID,
                            Username = u.Username,
                            TechnicalEmail = u.TechnicalEmail,
                            BusinessEmail = emails.FirstOrDefault(e => e.Key == u.UserID).Value
                        }).ToList(),
                        TotalItems = (int)wsResult.Value.Total
                    };
                }
            }
            catch (Exception e)
            {
                response = new ApiResponse<PaginatedResult<ReadModel.ExtractCustomer>>(MessageCodesCustomer.ERR_CUSTOMER_GET_BY_ID_FAILED)
                {
                    ExceptionMessage = e.ToString()
                };
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerCloudDetailsLite> GetCloudDetailsLite()
        {
            ApiResponse<ReadModel.CustomerCloudDetailsLite> response = new ApiResponse<ReadModel.CustomerCloudDetailsLite>()
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetCustomerCloudDetailsLite(UserContext.UserName);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.CustomerCloudDetailsLite>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_GET_CLOUD_DETAILS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> ToggleSmsTresholdLimitAlert(ToggleSmsTresholdLimitAlert toggleDto)
        {
            ApiResponse<bool> response;

            try
            {
                var validator = new CloudIsActiveValidator(this);
                var apiRequest = Helper.GetApiRequest(toggleDto);
                validator.Validate(apiRequest);

                response = ExecuteWorkflow<ToggleSmsTresholdLimitAlert, bool>(toggleDto);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_TOGGLE_SMS_TRESHOLD_ALERT_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> PutUserContacts(CloudUserContacts userContactsDto)
        {
            ApiResponse<bool> response;

            try
            {
                var validator = new CloudIsActiveValidator(this);
                var apiRequest = Helper.GetApiRequest(userContactsDto);
                validator.Validate(apiRequest);

                response = ExecuteWorkflow<CloudUserContacts, bool>(userContactsDto);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_UPDATE_USER_CONTACTS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> ResetPassword(ResetPassword resetPassword)
        {
            ApiResponse<bool> response;
            resetPassword.Login = UserContext.UserName;
            resetPassword.IdAnagrafica = UserContext.IDAnagraficaTechnorail.Value;

            try
            {
                var validator = new CloudIsActiveValidator(this);
                var apiRequest = Helper.GetApiRequest(resetPassword);
                validator.Validate(apiRequest);

                response = ExecuteWorkflow<ResetPassword, bool>(resetPassword);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_RESET_USER_PASSWORD_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> ChangePassword(ChangePassword changePassword)
        {
            ApiResponse<bool> response;

            changePassword.Login = UserContext.UserName;
            changePassword.IdAnagrafica = UserContext.IDAnagraficaTechnorail.Value;

            try
            {
                var validator = new CloudIsActiveValidator(this);
                var apiRequest = Helper.GetApiRequest(changePassword);
                validator.Validate(apiRequest);

                response = ExecuteWorkflow<ChangePassword, bool>(changePassword);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }


        [HttpPut]
        public ApiResponse<bool> PutCloudTresholdLimitAmount(CloudTresholdLimitAmount limitAmount)
        {
            ApiResponse<bool> response;

            try
            {
                var isActiveValidator = new CloudIsActiveValidator(this);
                var apiRequest = Helper.GetApiRequest(limitAmount);
                isActiveValidator.Validate(apiRequest);

                var validator = new PutCloudTresholdLimitAmountValidator(this);
                validator.Validate(limitAmount);

				response = ExecuteWorkflow<CloudTresholdLimitAmount, bool>(limitAmount);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_PUT_CLOUD_TRESHOLD_LIMIT_AMOUNT_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPost]
        public ApiResponse<string> CreateFriendCode(FriendCode friendCode)
        {
            ApiResponse<string> response;

            try
            {
                var validator = new CloudIsActiveValidator(this);
                var apiRequest = Helper.GetApiRequest(friendCode);
                validator.Validate(apiRequest);

                response = ExecuteWorkflow<FriendCode, string>(friendCode);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<string>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_CREATE_FRIEND_CODE_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> PutSharedFriendCode(SharedFriendCode friendCode)
        {
            ApiResponse<bool> response;

            try
            {
                var validator = new CloudIsActiveValidator(this);
                var apiRequest = Helper.GetApiRequest(friendCode);
                validator.Validate(apiRequest);

                response = ExecuteWorkflow<SharedFriendCode, bool>(friendCode);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_SET_SHARED_FRIEND_CODE_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<ReadModel.CustomerCloudContacts> GetCloudContacts(string cloudUsername)
        {
            //solo cart@aruba può usarlo 
            ApiResponse<ReadModel.CustomerCloudContacts> response = new ApiResponse<ReadModel.CustomerCloudContacts>()
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetCustomerCloudDetailsFromCloudUsername(cloudUsername);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<ReadModel.CustomerCloudContacts>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_GET_CLOUD_DETAILS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        public ApiResponse<List<ReadModel.CustomerCloud>> GetUsersByEmailAddress(string email)
        {
            //solo cart@aruba può usarlo 
            ApiResponse<List<ReadModel.CustomerCloud>> response = new ApiResponse<List<ReadModel.CustomerCloud>>()
            {
                Success = false
            };

            try
            {
                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                response.Body = readModel.GetCustomerCloudAccountsFromEmail(email);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<List<ReadModel.CustomerCloud>>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_GET_CLOUD_DETAILS_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        [HttpPut]
        public ApiResponse<bool> SetUserPassword(SetUserPasswordCloud setUserPasswordCloud)
        {
            //solo cart@aruba può usarlo 
            ApiResponse<bool> response = null;

            try
            {
                response = ExecuteWorkflow<SetUserPasswordCloud, bool>(setUserPasswordCloud);
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        MessageCodesCloud.ERR_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        /// <summary>
        /// Returns the ids of personal data tables, such as anagrafica, cloudcompting, clouduserid...
        /// </summary>
        /// <param name="taxCodeVatNumber"></param>
        /// <param name="customerCode"></param>
        /// <returns>A list of CustomerPersonalDataAssociations</returns>
        [HttpGet]
        public ApiResponse<List<ReadModel.CustomerPersonalDataAssociation>> GetPersonalDataAssociation([FromUri] string taxCodeVatNumber, [FromUri] int customerCode)
        {
            var response = new ApiResponse<List<ReadModel.CustomerPersonalDataAssociation>> { Success = false };

            try
            {
                List<ReadModel.CustomerPersonalDataAssociation> customerPersonalDataAssociations = new List<ReadModel.CustomerPersonalDataAssociation>();

                var readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                if (!string.IsNullOrEmpty(taxCodeVatNumber))
                    customerPersonalDataAssociations = readModel.GetPersonalDataAssociation(taxCodeVatNumber);
                else
                    customerPersonalDataAssociations = readModel.GetPersonalDataAssociation(customerCode);

                response.Body = customerPersonalDataAssociations;

                response.Success = true;
            }
            catch (Exception ex)
            {
                response = new ApiResponse<List<ReadModel.CustomerPersonalDataAssociation>>(MessageCodesCustomer.ERR_CUSTOMER_GET_PERSONAL_DATA_ASSOCIATION.AddPar(taxCodeVatNumber))
                {
                    ExceptionMessage = ex.ToString()
                };
            }



            return response;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public ApiResponse<bool> GetFoldersUser()
        {

            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {

                WFCMPFoldersParameter wFCMPFoldersParameter = new WFCMPFoldersParameter();

                if (UserContext.Provider == "CLOUD")
                    wFCMPFoldersParameter.userId = UserContext.ProviderLogin;
                else
                {
                    TECHNO_CLOUD_ReadModelInterface tECHNO_CLOUD_ReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                    wFCMPFoldersParameter.userId = tECHNO_CLOUD_ReadModelInterface.GetCloudComputingByIdLogin(UserContext.IDLoginTechnorail.Value)
                        .Where(x => x.ServiceState == CloudServiceState.Active).FirstOrDefault().Username;
                }
               
                response = ExecuteWorkflow<WFCMPFoldersParameter, bool>(wFCMPFoldersParameter);
                
            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        //Creare codice errore idoneo
                        MessageCodesCloud.ERR_CLOUD_AUTORECHARGE_API_FOLDER_INVALID)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        public ApiResponse<bool> PutFoldersUser()
        {

            ApiResponse<bool> response = new ApiResponse<bool>();
            try
            {

                WFCMPFoldersParameter wFCMPFoldersParameter = new WFCMPFoldersParameter();

                if (UserContext.Provider == "CLOUD")
                    wFCMPFoldersParameter.userId = UserContext.ProviderLogin;
                else
                {
                    TECHNO_CLOUD_ReadModelInterface tECHNO_CLOUD_ReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(UserContext);

                    wFCMPFoldersParameter.userId = tECHNO_CLOUD_ReadModelInterface.GetCloudComputingByIdLogin(UserContext.IDLoginTechnorail.Value)
                        .Where(x => x.ServiceState == CloudServiceState.Active).FirstOrDefault().Username;
                }

                response = ExecuteWorkflow<WFCMPFoldersParameter, bool>(wFCMPFoldersParameter);

            }
            catch (Exception ex)
            {
                response =
                    new ApiResponse<bool>(
                        //Creare codice errore idoneo
                        MessageCodesCloud.ERR_CLOUD_AUTORECHARGE_API_FOLDER_INVALID)
                    {
                        ExceptionMessage = ex.ToString()
                    };
            }

            return response;
        }
    }
}
