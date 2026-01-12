using Aruba.Common.Extensions.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.SmsHelpers
{
    public static class SecureSmsHttpWrapper
    {
        private const string CREDITS_REQ = "/Trend/CREDITS";
        private const string SEND_SMS_REQ = "/Trend/SENDSMS";
        private const string REMOVE_DELAYED_REQ = "/Trend/REMOVE_DELAYED";
        private const string MSG_STATUS_REQ = "/Trend/SMSSTATUS";
        private const string SMS_HISTORY_REQ = "/Trend/SMSHISTORY";
        private const string NUMBER_LOOKUP_REQ = "/OENL/NUMBERLOOKUP";
        private const string NEW_SMS_MO_REQ = "/OESRs/SRNEWMESSAGES";
        private const string SMS_MO_HIST_REQ = "/OESRs/SRHISTORY";
        private const string SMS_MO_BYID_REQ = "/OESRs/SRHISTORYBYID";
        private const string SUBACCOUNTS_REQ = "/Trend/SUBACCOUNTS";

        public static List<Credit> GetCredits(string hostname, string username, string password)
        {
            ResponseParser rp;
            Credit credit;
            List<Credit> credits;
            CreditType credit_type;
            Dictionary<string, string> base_params = new Dictionary<string, string>();
            base_params.Add("login", username);
            base_params.Add("password", password);
            var builder = new UriBuilder("https", hostname, 443);

            rp = MakeStdHTTPRequest(builder.Uri.AbsoluteUri, CREDITS_REQ, base_params);
            credits = new List<Credit>();
            while (rp.GoNextLine())
            {
                credit_type = rp.NextCreditType;
                credit = new Credit(credit_type, rp.NextNation, rp.NextInt);
                credits.Add(credit);
            }

            return credits;
        }

        private static ResponseParser MakeStdHTTPRequest(string hostname, string request, Dictionary<string, string> sparams)
        {
            string http_response = null;
            try
            {
                http_response = HttpWrapper.POST(hostname + request, sparams);
            }
            catch
            {
                throw;
            }

            ResponseParser rp = new ResponseParser(http_response);
            if (rp.Ok)
            {
                return rp;
            }
            else
            {
                throw new SMSCRemoteException(rp.ErrorCode, rp.ErrorMessage);
            }
        }
    }
}