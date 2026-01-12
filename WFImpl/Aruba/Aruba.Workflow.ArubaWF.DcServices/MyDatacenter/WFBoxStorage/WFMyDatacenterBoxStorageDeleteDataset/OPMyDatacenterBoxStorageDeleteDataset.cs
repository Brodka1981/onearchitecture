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
    public class OPMyDatacenterBoxStorageDeleteDataset : OperationBase<DTO.MyDatacenterBoxStorageDeleteDatasetParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageDeleteDatasetParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageDeleteDataset(DTO.MyDatacenterBoxStorageDeleteDatasetParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool deleteDatasetResult = false;

            try
            {
                deleteDatasetResult = technoServModelInterface.DeleteBoxStorageDataset(Parameter);
            }
            catch (Exception ex)
            {
                if (ex.InnerException is BoxStorageInternalException)
                {
                    BoxStorageInternalException bsie = ex.InnerException as BoxStorageInternalException;
                    var newEx = new Exception($"Internal Box Storage error - code: {bsie.ErrorCode} - message: {bsie.Message}");

                    if (bsie.Message.Contains("dataset is busy"))
                    {
                        //specific error for operation in progress
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETEDATASET_BUSY, newEx);
                    }
                    else
                    {
                        //throwing default exception
                        throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETEDATASET_FAILED, newEx);
                    }
                }
                else
                {
                    //throwing default exception
                    throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_DELETEDATASET_FAILED, ex);
                }
            }

            Result = deleteDatasetResult;
        }
    }
}
