using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.CBA_ServiceReference;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.ArubaWF.WFInvoice
{
    public class OPSetCustomerAreaInvoiceData : OperationBase<DTO.SetCustomerAreaInvoiceDataRequest, bool, NullWorkflowOperationValidator<DTO.SetCustomerAreaInvoiceDataRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPSetCustomerAreaInvoiceData(DTO.SetCustomerAreaInvoiceDataRequest parameter) : base(parameter) { }

        public override void Run()
        {
            Result = false;
            try
            {                
                var invoiceModelInterface = new INVOICE_ModelInterface(UserContext);
                Result = invoiceModelInterface.SetInvoicingData(Parameter);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesInvoice.ERR_SETINVOICEINGDATA_GENERIC)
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