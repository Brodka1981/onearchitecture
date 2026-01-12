using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class CloudGetUserCreditResult
    {
        public decimal AccountBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public int AccountID { get; set; }

        public CloudGetUserCreditResult(int accountID, decimal accountBalance, decimal availableBalance)
        {
            AccountBalance = accountBalance;
            AvailableBalance = availableBalance;
            AccountID = accountID;
        }
    }
}
