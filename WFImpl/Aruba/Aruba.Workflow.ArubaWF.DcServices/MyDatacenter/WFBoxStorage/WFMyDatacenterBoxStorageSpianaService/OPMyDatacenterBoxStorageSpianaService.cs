using Aruba.Interfaces.Helpers.Classidra;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.DcServices.MyDatacenter
{
    internal class OPMyDatacenterBoxStorageSpianaService : OperationBase<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter, bool, NullWorkflowOperationValidator<DTO.MyDatacenterBoxStorageSetServiceDisposedParameter>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPMyDatacenterBoxStorageSpianaService(DTO.MyDatacenterBoxStorageSetServiceDisposedParameter parameter) : base(parameter)
        {
        }


        public override void Reverse()
        {

        }

        public override void Run()
        {
            var technoServModelInterface = new TECHNO_SERV_ModelInterface(UserContext);
            bool spianaSmartStorageResult = false;
            try
            {
                spianaSmartStorageResult = technoServModelInterface.SetBoxStorageSpianato(Parameter);


            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesMyDatacenter.ERR_MYDC_BOXSTORAGE_REVOKE_FAILED.AddPar(Parameter.ServiceID.ToString(),Parameter.ServiceType.ToString()));
            }

            Result = spianaSmartStorageResult;
        }
    }
}