using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    public class OPMyDatacenterBoxStorageSetPassword : OperationBase<DTO.MyDatacenterBoxStorageSetPasswordParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageSetPasswordParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageSetPassword(DTO.MyDatacenterBoxStorageSetPasswordParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool setPasswordResult = false;
            if (Parameter.Password != null && Parameter.Password.GetClearTextValue().Length >= 10)
            {

                try
                {
                    setPasswordResult = technoServModelInterface.SetBoxStoragePassword(Parameter);
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_SETPASSWORD_FAILED, ex);
                }
            }
            else
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_SETPASSWORD_INVALID);
            }

            Result = setPasswordResult;
        }
    }
}
