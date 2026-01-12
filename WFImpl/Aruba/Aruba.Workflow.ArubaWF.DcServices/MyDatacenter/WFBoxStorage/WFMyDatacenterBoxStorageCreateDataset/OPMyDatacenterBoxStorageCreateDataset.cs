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
    public class OPMyDatacenterBoxStorageCreateDataset : OperationBase<DTO.MyDatacenterBoxStorageCreateDatasetParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageCreateDatasetParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageCreateDataset(DTO.MyDatacenterBoxStorageCreateDatasetParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool createDatasetResult = false;
            try
            {
                createDatasetResult = technoServModelInterface.CreateBoxStorageDataset(Parameter);
            }
            catch (Exception ex)
            {
                if (ex.InnerException is BoxStorageInternalException)
                {
                    BoxStorageInternalException bsie = ex.InnerException as BoxStorageInternalException;
                    var newEx = new Exception($"Internal Box Storage error - code: {bsie.ErrorCode} - message: {bsie.Message}");

                    if (bsie.ErrorCode.ToString() == "VALIDATION_ERROR" && bsie.Message.Contains("out of space"))
                    {

                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATEDATASET_OUTOFSPACE, newEx);
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATEDATASET_FAILED, newEx);
                    }
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_CREATEDATASET_FAILED, ex);
                }
            }

            Result = createDatasetResult;
        }
    }
}
