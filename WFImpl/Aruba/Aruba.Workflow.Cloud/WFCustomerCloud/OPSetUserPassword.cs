using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Cloud
{
    internal class OPSetUserPassword : OperationBase<DTO.SetUserPasswordCloud, bool, SetUserPasswordValidator>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPSetUserPassword(DTO.SetUserPasswordCloud parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {

                TECHNO_CLOUD_ReadModelInterface readModel = new TECHNO_CLOUD_ReadModelInterface(UserContext);
                CustomerCloudContacts result = readModel.GetCustomerCloudDetailsFromCloudUsername(Parameter.Username);
                if (result == null)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_DOES_NOT_EXIST);
                }
                if (result.UserId == 0 || string.IsNullOrEmpty(result.Username) || !string.Equals(result.Username.Trim(), Parameter.Username.Trim(), StringComparison.InvariantCultureIgnoreCase))
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED, "userId, status or Username not valid");
                }

                var model = new TECHNO_CLOUD_ModelInterface(UserContext);
                Result = model.SetUserPassword(result.UserId, Parameter.Password.GetClearTextValue());

            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CUSTOMER_CLOUD_CHANGE_PASSWORD_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
        }
    }
}