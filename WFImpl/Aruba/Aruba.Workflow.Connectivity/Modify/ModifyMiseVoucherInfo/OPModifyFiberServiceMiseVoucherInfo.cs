using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Globalization;
using System.Text;

namespace Aruba.Workflow.Connectivity
{
    public class OPModifyFiberServiceMiseVoucherInfo : OperationBase<Business.DTO.SetFiberServiceMiseVoucherInfoRequest, bool, NullWorkflowOperationValidator<Business.DTO.SetFiberServiceMiseVoucherInfoRequest>>

    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        private DELIVERY_ModelInterface deliveryModelInterface;
        private DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public override void Reverse() {}

        public OPModifyFiberServiceMiseVoucherInfo(Business.DTO.SetFiberServiceMiseVoucherInfoRequest parameter) : base(parameter) {}

        public override void Run()
        {
            try
            {
                deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
                deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
                var service = deliveryReadModelInterface.GetFiberService(Parameter.ServiceId);

                if (service == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_GENERIC_SERVICENOTEXIST);
                }

                //init transaction
                deliveryModelInterface.BeginTransaction();

                //set voucher and note
                deliveryModelInterface.SetFiberServiceMiseVoucherInfo(Parameter.ServiceId, Parameter.Code?.Trim(), Parameter.RequestDate);
                
                if(!Parameter.SkipNote)
                deliveryModelInterface.InsertServiceNote(Parameter.ServiceId, GetNoteContent(Parameter.Code?.Trim(), Parameter.RequestDate, Parameter.Note), Parameter.OperatorName);

                //commit transaction
                deliveryModelInterface.CommitTransaction();
            }
            catch (Exception ex)
            {
                //rool back transaction
                deliveryModelInterface.RollbackTransaction();
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_SETMISEVOUCHER_OPERATIONFAILURE, ex);
            }
        }

        private string GetNoteContent(string code, DateTime requestDate, string note)
        {
            var result = new StringBuilder();
            result.Append($"<p>Codice BUL: {code}</p>");
            result.Append($"<p>Data richiesta: {requestDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)}</p>");
            result.Append($"<p>Note: {note}</p>");

            return result.ToString();
        }
    }
}
