using Aruba.Business.Infrastructure.Model.DTO.Operator;
using Aruba.Interfaces.Infrastructure.Model;
using Aruba.Interfaces.Infrastructure.Model.MessageCodes;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using Aruba.Workflow.Operator.Infrastructure.WFOperator.Helpers;
using System;
using System.Configuration;
using DTO = Aruba.Business.Infrastructure.Model.DTO;

namespace Aruba.Workflow.Operator.Infrastructure.WFOperator.Operations
{
    public class OPPostOperatorCerbero : OperationBase<DTO.Operator.PostOperatorCerberoParameter, DTO.Operator.PostOperatorRegistryParameter, NullWorkflowOperationValidator<DTO.Operator.PostOperatorCerberoParameter>>
    {
        #region Constructor

        public OPPostOperatorCerbero(DTO.Operator.PostOperatorCerberoParameter parameter) : base(parameter) { }

        #endregion

        #region Overrides

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        #endregion

        #region Run method

        public override void Run()
        {
            var registryModel = new REGISTRY_ModelInterface(UserContext);
            var commSysModel = new COMMSYS_ModelInterface(UserContext);
            var custModel = new CUST_ReadModelInterface(UserContext);

            var createdOnUtc = DateTime.UtcNow;
            var createdBy = UserContext.UserName;

            var cerberoResultCodeUserAlreadyPresent = Convert.ToInt32(ConfigurationManager.AppSettings.Get("InfrastructureOperator_CerberoResponseResultCode_UserAlreadyPresent"));
            var cerberUserRoleIdsStr = ConfigurationManager.AppSettings.Get("InfrastructureOperator_CerberoUserRoleIds");
            var cerberUserRoleIds = !string.IsNullOrEmpty(cerberUserRoleIdsStr) ? Array.ConvertAll(cerberUserRoleIdsStr.Split(','), s => int.Parse(s)) : null;  

            Result = new PostOperatorRegistryParameter
            {
                Username = Parameter.Username,
                SubjectId = Parameter.SubjectId,
                RoleIds = Parameter.RoleIds,
                CreatedBy = createdBy,
                CreatedOnUtc = createdOnUtc,
                IsNew = false,
                UserId = null,
                AlreadyExistsOnCerbero = false
            };

            var user = registryModel.GetUserByUsername(Parameter.Username);
            if (user != null && user.StatusId == (int)OperatorStatuses.Deleted)
            {
                Result.IsNew = false;
                Result.UserId = user.UserId;
                Result.AlreadyExistsOnCerbero = true;

                WFOperatorHelper.SetCerberoUserEnableStatus(ClientIP, Parameter.Username, true);
            }
            else
            {
                Result.IsNew = true;

                //mapping subject_id -> (cerbero)company_id
                var companyCode = custModel.GetCompanyCodeById(Parameter.SubjectId);
                if (string.IsNullOrEmpty(companyCode))
                    throw new Exception("Cannot find a valid company with subject id = " + Parameter.SubjectId.ToString());
                var cerberoCompanyId = custModel.Get_CerberoCompanyId_By_CompanyCode(companyCode);
                if (cerberoCompanyId == null)
                    throw new Exception("Cannot find cerbero company id for subject id = " + Parameter.SubjectId.ToString());

                var serviceManager = new ServiceManager();
                WSCerberoClient cerberoService = serviceManager.GetCerberoService();                
                Response result = cerberoService.CreateUser(new CreateUserRequest
                {
                    IPRequest = ClientIP,
                    UserName = Parameter.Username,
                    Password = Parameter.CryptedPassword.GetClearTextValue(), // Decrypted
                    UserRoleIds = cerberUserRoleIds
                }, 
                idCompany: cerberoCompanyId.Value);

                if (!result.ResponseResult.Success)
                {
                    if (result.ResponseResult.Code != cerberoResultCodeUserAlreadyPresent)
                        throw new WorkflowOperationException(MessageCodesOperator.ERR_OPERATOR_CREATE_CERBERO_LOGIN_FAILED)
                        {
                            SystemException = new Exception(string.Format("CreateUser failed {0}", result.ResponseResult.Message))
                        };

                    Result.AlreadyExistsOnCerbero = true;
                }
            }
        }

        #endregion

        #region Reverse method

        public override void Reverse()
        {
            /* If is new User on Cerbero should be disabled */
            if (Result != null && !Result.AlreadyExistsOnCerbero)
                WFOperatorHelper.SetCerberoUserEnableStatus(ClientIP, Parameter.Username, false);
        }

        #endregion
    }
}