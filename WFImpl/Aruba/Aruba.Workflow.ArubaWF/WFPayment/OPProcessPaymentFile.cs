using System.IO;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ImportPaymentProvider;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    class OPProcessPaymentFile : OperationBase<DTO.PaymentFileProcessRequest, DecodedPaymentFile, ProcessPaymentFileValidator>
    {
        private COMM_ReadModelInterface _readModelInterface;
        private IImportPaymentProvider _importInterface;

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public OPProcessPaymentFile(DTO.PaymentFileProcessRequest parameter) : base(parameter) { }


        public override void Run()
        {
            try
            {
                _readModelInterface = new COMM_ReadModelInterface(UserContext);
                PaymentFileInfo paymentFileInfo =
                    _readModelInterface.GetPaymentFiles(paymentFileID: Parameter.PaymentFileID).PaymentFileInfoList.SingleOrDefault();
                if (paymentFileInfo == null)
                {
                    throw new WorkflowOperationException(
                        MessageCodesPayment.ERR_GET_PAYMENT_FAILED.AddPar(Parameter.PaymentFileID));
                }

                _importInterface =
                    ImportPaymentProviderFactory.Create_ImportPaymentProvider(paymentFileInfo.PaymentFileTypeID);
                byte[] content = File.ReadAllBytes(paymentFileInfo.Filename);
                DecodedPaymentFile decodedPaymentFile = _importInterface.ReadFile(Parameter.PaymentFileID, content);

                Result = decodedPaymentFile;
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_PAYMENT_POSTPAYMENT_FAILED)
                {
                    SystemException = ex
                };
            }
        }

        public override void Reverse()
        {

        }

    }
}
