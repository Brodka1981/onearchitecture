using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using CommonConfig = Aruba.Workflow.WebApi.Common;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCreateLogin : OperationBase<DTO.CreateLogin, DTO.CreatedLogin, CreateLoginValidator>
    {
        private DTO.CreatedLogin CreatedLogin { get; set; }
        private DTO.FreeInternet CreatedFreeInternet { get; set; }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCreateLogin(DTO.CreateLogin parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                if (Parameter.GeneratePassword)
                {
                    CUST_ModelInterface custModelInterface = new CUST_ModelInterface(UserContext);
                    Parameter.Password = new SecureString(custModelInterface.GeneratePassword());
                }

                TECHNO_CUST_ReadModelInterface readModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                CreatedLogin = readModel.CreateLoginCerbero(Parameter.IDAnagrafica, Parameter.Password.GetClearTextValue(), Parameter.ClientIP);

                if (CreatedLogin == null)
                {
                    throw new Exception(string.Join(",", Parameter.IDAnagrafica, Parameter.Password, ClientIP));
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
                    {
                        SystemException = new Exception("CreateLoginCerbero failed")
                    };
                }

                CreatedFreeInternet = readModel.CreateFreeInternetForLogin(Parameter.IDAnagrafica, CreatedLogin.IdLogin, Parameter.ClientIP);
                if (!CreatedFreeInternet.Success)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
                    {
                        SystemException = new Exception("createFreeInternetResult failed")
                    };
                }

                var cerberoService = new ServiceManager().GetCerberoService();

                var result = cerberoService.CreateUserAruba(new ServiceReferences.CerberoService.CreateUserRequest
                {
                    UserName = CreatedLogin.Login,
                    IPRequest = Parameter.ClientIP,
                    Password = Parameter.Password.GetClearTextValue()
                });

                if (!result.ResponseResult.Success)
                {
                    throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
                    {
                        SystemException = new Exception(string.Join("CreateUserAruba failed {0}", result.ResponseResult.Result))
                    };
                }
                                
                Result = CreatedLogin;
            }
            catch (WorkflowOperationException wex)
            {
                throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
                {
                    SystemException = wex
                };
            }
            //catch (Exception e)
            //{
            //    throw new WorkflowOperationException(MessageCodesCustomer.ERR_LOGIN_CREATE_FAILED)
            //    {
            //        SystemException = e
            //    };
            //}
        }

        public override void Reverse()
        {
            if (CreatedLogin != null)
            {
                TECHNO_CUST_ReadModelInterface readModel = new TECHNO_CUST_ReadModelInterface(UserContext);
                readModel.DisableLogin(Parameter.IDAnagrafica, CreatedLogin.IdLogin);
            }

            if (CreatedFreeInternet != null && CreatedFreeInternet.OrderId.HasValue)
            {
                TECHNO_SERV_ReadModelInterface servReadModel = new TECHNO_SERV_ReadModelInterface(UserContext);
                servReadModel.CancelOrder(CreatedFreeInternet.OrderId.Value);
            }
        }
    }
}
