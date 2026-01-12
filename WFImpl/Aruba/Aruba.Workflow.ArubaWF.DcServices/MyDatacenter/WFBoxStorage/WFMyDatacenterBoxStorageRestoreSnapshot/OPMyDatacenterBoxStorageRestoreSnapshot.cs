using Aruba.Interfaces.Common;
using Aruba.Interfaces.Model;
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
    public class OPMyDatacenterBoxStorageRestoreSnapshot : OperationBase<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageRestoreSnapshotParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageRestoreSnapshot(DTO.MyDatacenterBoxStorageRestoreSnapshotParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool restoreSnapshot = false;
            try
            {
                restoreSnapshot = technoServModelInterface.RestoreBoxStorageSnapshot(Parameter);
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_RESTORESNAPSHOT_FAILED, ex);
            }



            Result = restoreSnapshot;
        }
    }
}
