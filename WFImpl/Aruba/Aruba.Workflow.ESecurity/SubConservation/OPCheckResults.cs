using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ESecurity.SubConservation
{
    public class OPCheckResults : OperationBase<DTO.ProcessSubConservationServices, ReadModel.ManageSubConservationServicesResult, NullWorkflowOperationValidator<DTO.ProcessSubConservationServices>>
    {
        public OPCheckResults(DTO.ProcessSubConservationServices parameter) : base(parameter)
        {
        }

        public override bool CanRetry
        { get { return true; } }

        public override bool CanReverse
        { get { return true; } }

        public override void Reverse()
        {
            
        }

        public override void Run()
        {
            Result = Parameter.OperationResults;
            CheckResultErrors(Result);
        }


        private void CheckResultErrors(ReadModel.ManageSubConservationServicesResult result)
        {
            bool isSuspension = true;
            List<Business.ReadModel.ManageSubConservationServices> opResult = result.Results;

            bool docflyError = opResult.Any(x => x.DocFlyResult?.Success == false);
            bool deliveryError = opResult.Any(y => y.DeliveryResult?.Success == false);

            //Checking results
            if (docflyError || deliveryError)
            {
                //Controllo il tipo di operazione
                isSuspension = opResult.First().OperationType == Business.ReadModel.SubConservationServiceOperationTypes.Suspend;


                string errMsg = String.Empty;

                if (docflyError)
                {
                    errMsg = "Errors occur when suspending/deleting services on DocFly provosionig:\n";
                    foreach (var de in opResult.Where(x => x.DocFlyResult?.Success == false))
                    {
                        errMsg += String.Format("ServiceID: {0:d}, Operation: {1}, Error: {2}\n",
                            de.ServiceID,
                            Enum.GetName(typeof(ReadModel.SubConservationServiceOperationTypes), de.OperationType),
                            de.DocFlyResult.ErrorMessage);
                    }
                }

                if (deliveryError)
                {
                    errMsg += "Errors occur when suspending/deleting services on ArubaDelivery:\n";
                    foreach (var ad in opResult.Where(y => y.DeliveryResult?.Success == false))
                    {
                        errMsg += String.Format("ServiceID: {0:d}, Operation: {1}, Error: {2}\n", 
                            ad.ServiceID,
                            Enum.GetName(typeof(ReadModel.SubConservationServiceOperationTypes), ad.OperationType), 
                            ad.DeliveryResult.Error);
                    }
                }

                MessageCode mc = isSuspension ? MessageCodesESecurity.ERR_SUBCONS_WF_SUSPEND_SERVICE : MessageCodesESecurity.ERR_SUBCONS_WF_DELETE_SERVICE;
                //generating workflow exception
                throw new WorkflowOperationException(mc.AddPar(errMsg)); 
            }
        }
    }
}
