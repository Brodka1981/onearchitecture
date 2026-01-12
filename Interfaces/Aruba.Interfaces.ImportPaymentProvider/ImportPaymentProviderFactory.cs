using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.ImportPaymentProvider.BancaSella;
using Aruba.Interfaces.ReadModel;
using Aruba.ServiceReferences.CBASEC_ServiceReference;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel;

namespace Aruba.Interfaces.ImportPaymentProvider
{
    public static class ImportPaymentProviderFactory
    {
        public static IImportPaymentProvider Create_ImportPaymentProvider(int PaymentFileTypeID)
        {
            COMM_ReadModelInterface readModel = new COMM_ReadModelInterface(null);

            PaymentFileType PaymentFileType =  readModel.GetPaymentFileTypes(PaymentFileTypeID).FirstOrDefault();
            if (PaymentFileType == null)
            {
                throw new WorkflowOperationException(MessageCodesImportPayment.ERR_IMPORTPAYMENT_FILETYPE_NOT_EXIST);
            }

            string providerName = PaymentFileType.ImportPaymentProviderType;
            if (String.IsNullOrEmpty(providerName))
            {
                throw new WorkflowOperationException(MessageCodesImportPayment.ERR_IMPORTPAYMENT_PROVIDER_NOT_SPECIFIED);
            }

            var providerType  = Type.GetType(providerName, true);
            if (providerType == null)
            {
                throw new WorkflowOperationException(MessageCodesImportPayment.ERR_IMPORTPAYMENT_PROVIDER_NOT_IMPLEMENTED);
            }

            return (IImportPaymentProvider)Activator.CreateInstance(providerType);
        }
    }
}
