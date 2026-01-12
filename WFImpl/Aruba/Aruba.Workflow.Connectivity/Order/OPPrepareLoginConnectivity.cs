using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Cerbero = Aruba.ServiceReferences.CerberoService;

namespace Aruba.Workflow.Connectivity
{
    public class OPPrepareLoginConnectivity : OperationBase<DTO.ConnectivityOrder, ReadModel.ConnectivityLoginInfo, NullWorkflowOperationValidator<DTO.ConnectivityOrder>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        public OPPrepareLoginConnectivity(DTO.ConnectivityOrder parameter) : base(parameter) { }

        private readonly ServiceManager serviceManager = new ServiceManager();

        private CONNECTIVITY_ReadModelInterface connectivityReadModelInterface;
        private TECHNO_CUST_ReadModelInterface technoCustReadModelInterface;

        ReadModel.ConnectivityLoginInfo createdLoginInfo;

        public override void Run()
        {
            int loginId = Parameter.LoginId;
            DTO.Enums.ConnectivityType connectivityType = Parameter.ConnectivityType;
            bool firstPurchase = !Parameter.ServiceId.HasValue;

            try
            {
                connectivityReadModelInterface = new CONNECTIVITY_ReadModelInterface(UserContext);
                technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

                if (connectivityType == DTO.Enums.ConnectivityType.ADSL && firstPurchase)
                {
                    bool loginHasAdslService = !connectivityReadModelInterface.CheckADSLLoginAvailability(loginId);

                    if (loginHasAdslService)
                    {
                        Result = CreateNewLogin(Parameter.CustomerId);
                    }
                }

                if (Result == null)
                {
                    Result = GetExistingLogin(Parameter.LoginId);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_CREATE_LOGIN_FAILED.AddPar("Generic error"), ex);
            }
        }

        private ReadModel.ConnectivityLoginInfo CreateNewLogin(int customerId)
        {
            var custModelInterface = new CUST_ModelInterface(UserContext);
            string password = custModelInterface.GeneratePassword();

            DTO.CreatedLogin createdLogin = technoCustReadModelInterface.CreateLoginCerbero(customerId, password, ClientIP);
            if (createdLogin == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_CREATE_LOGIN_FAILED.AddPar("Unable to store new login in DB"));
            }

            createdLoginInfo = new ReadModel.ConnectivityLoginInfo
            {
                IsNew = true,
                LoginID = createdLogin.IdLogin.Value,
                Login = createdLogin.Login
            };

            var cerberoService = serviceManager.GetCerberoService();
            Cerbero.Response result;
            try
            {
                result = cerberoService.CreateUserAruba(new Cerbero.CreateUserRequest
                {
                    UserName = createdLogin.Login,
                    IPRequest = ClientIP,
                    Password = password
                });
            }
            catch (Exception ex)
            {
                string errorDetails = string.Format("Client error while calling WsCerbero/CreateUserAruba: {0}", ex.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_CREATE_LOGIN_FAILED.AddPar(errorDetails), ex);
            }

            if (!result.ResponseResult.Success)
            {
                string errorDetails = string.Format("Service WsCerbero/CreateUserAruba returned error: {0}-{1}", result.ResponseResult.Code, result.ResponseResult.Message);
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_CREATE_LOGIN_FAILED.AddPar(errorDetails));
            }

            return new ReadModel.ConnectivityLoginInfo
            {
                IsNew = true,
                LoginID = createdLogin.IdLogin.Value,
                Login = createdLogin.Login
            };
        }

        private ReadModel.ConnectivityLoginInfo GetExistingLogin(int loginId)
        {
            ReadModel.LoginInfo loginInfo = technoCustReadModelInterface.GetLoginByLoginId(loginId);
            if (loginInfo == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_ORDER_USER_NOT_FOUND.AddPar(loginId));
            }

            return new ReadModel.ConnectivityLoginInfo
            {
                IsNew = false,
                LoginID = loginInfo.IDLogin,
                Login = loginInfo.Login
            };
        }

        public override void Reverse()
        {
            int customerId = Parameter.CustomerId;
            ReadModel.ConnectivityLoginInfo loginInfo = Result ?? createdLoginInfo;

            if (loginInfo != null && loginInfo.IsNew)
            {
                technoCustReadModelInterface.DisableLogin(customerId, loginInfo.LoginID);
            }
        }
    }
}