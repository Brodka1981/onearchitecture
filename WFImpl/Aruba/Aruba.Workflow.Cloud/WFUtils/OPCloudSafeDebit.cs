using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;


namespace Aruba.Workflow.Cloud
{
    public class OPCloudSafeDebit : OperationBase<DTO.CloudSafeDebitRequest, CloudSafeDebitResult, NullWorkflowOperationValidator<DTO.CloudSafeDebitRequest>>
    {
        #region Properties

        private TECHNO_CLOUD_ModelInterface _technoCloudModelInterface;
        private int _userID { get; set; }
        private int _companyID { get; set; }
        private decimal _amount { get; set; }
        private int _isRefund { get; set; }
        private string _notes { get; set; }
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        #endregion

        #region Constructors

        public OPCloudSafeDebit(DTO.CloudSafeDebitRequest parameters) : base(parameters)
        {
            _userID = parameters.UserID;
            _amount = parameters.Amount;
            _isRefund = parameters.IsRefund;
            _notes = parameters.Notes;

            _technoCloudModelInterface = new TECHNO_CLOUD_ModelInterface(UserContext);
        }

        #endregion

        #region Methods
        public override void Reverse() { }


        public override void Run()
        {
            Result = new CloudSafeDebitResult();

            //Controllo se è un reseller:
            //var company = _technoCloudModelInterface.getCompany(_companyID);

            _notes ="ONEARK|CloudSafeDebit : " + _notes;
            if (CheckCredit())
            {
                DTO.CloudDebitUserAccountResult debitUser = _technoCloudModelInterface.CloudDebitUserAccount(_userID, _amount, _notes);
                Result.Success = debitUser.Success;
                Result.Message = debitUser.Message;
            }
            else
            {
                //Se non passa il check del credito, significa che l'utente 
                //non ha abbastanza credito.
                Result.Success = false;
                Result.Message = "User has not enough credit";
            }
        }

        private bool CheckCredit()
        {
            bool result = true;
            if (_isRefund == 0)
            {
                CloudGetUserCreditResult getCreditResult = _technoCloudModelInterface.GetUserCredit(_userID);
                if (getCreditResult.AvailableBalance < this._amount) result = false;
            }
            return result;
        }

        private CloudUser GetRequestedUser()
        {

            try
            {
                return _technoCloudModelInterface.GetCloudUserByID(_userID);
            }
            catch(Exception ex)
            {
                Result = new CloudSafeDebitResult();
                Result.Success = false;
                Result.Message = ex.Message;
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CLOUDSAFEDEBIT_NOTFOUND_USERID);
            }
        }
        
        #endregion

    }

}
