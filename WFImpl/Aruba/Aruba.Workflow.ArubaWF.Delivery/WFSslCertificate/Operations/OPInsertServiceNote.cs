using Aruba.Business.DTO.SslCertificate;
using Aruba.Business.ReadModel.SslCertificate;
using Aruba.Interfaces.Model;
using System;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public class OPInsertServiceNote : OperationBase<SslInsertServiceNoteRequest, SslInsertServiceNoteResult, NullWorkflowOperationValidator<SslInsertServiceNoteRequest>>
    {
        public OPInsertServiceNote(SslInsertServiceNoteRequest parameter) : base(parameter)
        { }

        public override bool CanRetry { get { return true; } }
        public override bool CanReverse { get { return false; } }
        
        public override void Run()
        {
            Result = new SslInsertServiceNoteResult();

            if (Parameter != null && !string.IsNullOrWhiteSpace(Parameter.Operator) && !string.IsNullOrWhiteSpace(Parameter.Text))
            {
                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                delivery_ModelInterface.InsertServiceNote(Parameter.ServiceID, Parameter.Text, Parameter.Operator);
                Result.Inserted = true;
            }
            else
            {
                Result.Inserted = false;
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
