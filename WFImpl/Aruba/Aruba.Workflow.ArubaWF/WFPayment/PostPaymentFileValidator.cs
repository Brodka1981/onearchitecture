using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;



namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class PostPaymentFileValidator : WorkflowOperationValidatorBase<DTO.PaymentFile>
    {
        COMM_ReadModelInterface readModel;   
      

        public override void Validate(DTO.PaymentFile body)
        {
            readModel = new COMM_ReadModelInterface(UserContext);

            if (body == null)
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_FILE_DATA_REQUIRED);

            int validationErrorcode = readModel.CheckPaymentFileValidity(body);


            //filename exists for the company
            if (validationErrorcode == 1001)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_FILE_FILENAME_REQUIRED.AddPar(body.Filename, body.CompanyCode));
            }

            //filesize not valid
            if (validationErrorcode == 2001)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_FILE_SIZE_REQUIRED);

            }

            //file extension not valid for the filetype
            if (validationErrorcode == 3001)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_FILE_EXTENSION_REQUIRED);

            }

            //invalid fileType
            if (validationErrorcode == 4001)
            {
                throw new WorkflowOperationException(MessageCodesPayment.VLD_PAYMENT_FILE_TYPE_REQUIRED);

            }          

        }       
    }
}
