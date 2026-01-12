using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.CerberoService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateSimpleCustomer : OperationBase<DTO.SimpleCustomer, ReadModel.SimpleCustomerResponse, SimpleCustomerValidator>
    {
       
        public OPCreateSimpleCustomer(SimpleCustomer parameter) : base(parameter) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse() { throw new NotImplementedException(); }

        public override void Run()
        {
            TECHNO_CUST_ReadModelInterface technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);

            Parameter.Email = Parameter.Email.Trim();
            int idAnagrafica;
            CreatedLogin createdLogin;

            idAnagrafica = insertSimpleCustomer(technoCustReadModelInterface);
            createdLogin = createLogin(technoCustReadModelInterface, idAnagrafica);
            createCerberoUser(createdLogin);
            var ssoToken = GetSsoToken(createdLogin.Login,Parameter.Password,Parameter.ClientIP);
            
            Result = new ReadModel.SimpleCustomerResponse()
            {
                IdAnagrafica = idAnagrafica,
                IdLogin = (int)createdLogin.IdLogin,
                Login = createdLogin.Login,
                SsoToken = ssoToken ?? ""
            };
        }
        private int insertSimpleCustomer(TECHNO_CUST_ReadModelInterface technoCustReadModelInterface)
        {
            int idAnagrafica;
            try
            {
                idAnagrafica = technoCustReadModelInterface.InsertSimpleCustomer(Parameter.Email, Parameter.MobilePhoneNumber);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_INSERT_SIMPLE_CUSTOMER)
                {
                    SystemException = ex
                };
            }

            return idAnagrafica;
        }

        private CreatedLogin createLogin(TECHNO_CUST_ReadModelInterface technoCustReadModelInterface, int idAnagrafica)
        {
            CreatedLogin createdLogin;
            try
            {
                createdLogin = technoCustReadModelInterface.CreateLoginCerbero(idAnagrafica, Parameter.Password, Parameter.ClientIP);

                if (createdLogin == null)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
                    {
                        SystemException = new Exception("CreateLoginCerbero failed")
                    };
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return createdLogin;
        }

        private string GetSsoToken(string userName, string password,string clientIp)
        {

            var cerberoService = new ServiceManager().GetCerberoService();
            string ssoToken = string.Empty;
            try
            {
                var tokenReqest = new CreateUserSsoTokenRequest()
                {
                    UserName = userName,
                    Password = password,
                    IPRequest = clientIp,
                };
                var tokenExpiry = Convert.ToInt32(ConfigurationManager.AppSettings["TokenExpiry"]);
                var CompanyCode = ConfigurationManager.AppSettings["CompanyCode"].ToStringEx("Aruba");
                var companyID = GetCompanyId(CompanyCode);
                var resultToken = cerberoService.CreateUserSsoTokenExpiry(tokenReqest, tokenExpiry, companyID);

                if (resultToken.ResponseResult.Success)
                {
                    var userAuthSsoToken = new DTO.UserAuthSsoToken();
                    userAuthSsoToken.CompanyCode = CompanyCode;
                    userAuthSsoToken.Login = userName;
                    userAuthSsoToken.CerberoToken = resultToken.ResponseData.userSsoToken;
                    return userAuthSsoToken.FormatSsoToken();
                }
            }
            catch (Exception)
            {
                // error handling
            }

            return string.Empty;
        }

        private int GetCompanyId(string CompanyCode)
        {
            var dalCommSys = new ArubaCommSysFullDAL();

            int companyID = dalCommSys.Context.Get_CerberoCompanyId_By_CompanyCode(CompanyCode).FirstOrDefault().GetValueOrDefault();
            return companyID;
        }
        private void createCerberoUser(CreatedLogin createdLogin)
        {
            try
            {
                var cerberoService = new ServiceManager().GetCerberoService();

                var result = cerberoService.CreateUserAruba(new ServiceReferences.CerberoService.CreateUserRequest
                {
                    UserName = createdLogin.Login,
                    IPRequest = Parameter.ClientIP,
                    Password = Parameter.Password
                });

                if (!result.ResponseResult.Success)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
                    {
                        SystemException = new Exception(string.Join("CreateUserAruba failed {0}", result.ResponseResult.Result))
                    };
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
