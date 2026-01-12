using Aruba.Business.DTO;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.Sms
{
    public class WFEditTrendooAfterSubentro : WorkflowBase<SmsMobytUpdateTrendooSubentro, bool, NullWorkflowOperationValidator<SmsMobytUpdateTrendooSubentro>>
    {
        #region Constructor

        public WFEditTrendooAfterSubentro(MessageBrokerRequest message) : base(message) { }

        #endregion

        public override ObservableCollection<IOperationBase> GetSteps()
        {
            var steps = new ObservableCollection<IOperationBase>();

            var operationPar = Parameter;
            //first op is for retrieving data about the login linked to idsmsmobyt
            steps.Add(new OPGetSubaccount(operationPar));
            //second op is for updating trendoo
            steps.Add(new OPUpdateTrendooSubAccount(new RS.Subaccount()));

            return steps;
        }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }
        public override void SetOperationParameter(IOperationBase operation, IOperationBase previousOperation)
        {
            switch (CurrentStepNumber)
            {
                case 1:
                    break;
                case 2:
                    {
                        var currentStep = operation as OPUpdateTrendooSubAccount;
                        var subaccount = GetStepOperation<OPGetSubaccount>().Result;
                        currentStep.Parameter.Address = subaccount.Address;
                        currentStep.Parameter.City = subaccount.City;
                        currentStep.Parameter.Company_name = subaccount.Company_name;
                        currentStep.Parameter.Credit_mode = subaccount.Credit_mode;
                        currentStep.Parameter.Email = subaccount.Email;
                        currentStep.Parameter.Fiscal_code = subaccount.Fiscal_code;
                        currentStep.Parameter.IdSubaccount = subaccount.IdSubaccount;
                        currentStep.Parameter.InvoicingEmail = subaccount.InvoicingEmail;
                        currentStep.Parameter.Login = subaccount.Login;
                        currentStep.Parameter.Mobile = subaccount.Mobile;
                        currentStep.Parameter.Name = subaccount.Name;
                        currentStep.Parameter.Password = subaccount.Password;
                        currentStep.Parameter.Province = subaccount.Province;
                        currentStep.Parameter.Surname = subaccount.Surname;
                        currentStep.Parameter.Vat_number = subaccount.Vat_number;
                        currentStep.Parameter.Zip = subaccount.Zip;
                        currentStep.Parameter.Fax = subaccount.Fax;

                        break;
                    }
            }
        }

    }
}
