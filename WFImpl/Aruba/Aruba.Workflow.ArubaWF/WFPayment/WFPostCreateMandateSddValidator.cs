using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ArubaWF.WFPayment
{
    public class WFPostCreateMandateSddValidator : WorkflowOperationValidatorBase<CreateMandateSddRequest>
    {
        public override void Validate(CreateMandateSddRequest request)
        {
            //check iban
            if (!ValidationHelper.IsValidFormalIban(request.Debtor.Iban))
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_POSTCREATEMANDATESDD_FAILED.AddPar(CreateMandateSddResponseCode.IbanGenericFail.ToString()));
            }

            //check fiscal code
            if (
                request.Debtor.Type == DebtorType.NaturalPerson
                 &&
                 !FiscalValidator.IsFormalFiscalCodeValid(request.Debtor.FiscalCode, request.Debtor.CountryCode, true)
                )
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_POSTCREATEMANDATESDD_FAILED.AddPar(CreateMandateSddResponseCode.FiscalCodeLenght.ToString()));
            }

            //check vat number
            if (
                request.Debtor.Type == DebtorType.LegalPerson
                 &&
                 !FiscalValidator.IsVatValid(request.Debtor.FiscalCode, request.Debtor.CountryCode)
                )
            {
                throw new WorkflowOperationException(MessageCodesPayment.ERR_POSTCREATEMANDATESDD_FAILED.AddPar(CreateMandateSddResponseCode.VatNumberLenght.ToString()));
            }
        }
    }
}
