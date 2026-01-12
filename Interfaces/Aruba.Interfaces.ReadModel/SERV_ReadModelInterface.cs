using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.ReadDAL;
using System;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;

namespace Aruba.Interfaces.ReadModel
{
    public class SERV_ReadModelInterface : ModelInterfaceBase
    {
        private ArubaDeliveryReadDAL dal = new ArubaDeliveryReadDAL();

        private string baseUrl = ConfigurationManager.AppSettings["Sms.Mobyt.ApiUrl"];
        private string usr = ConfigurationManager.AppSettings["Sms.Mobyt.ApiUrl.Usr"];
        private string pwd = ConfigurationManager.AppSettings["Sms.Mobyt.ApiUrl.Pwd"];

        public SERV_ReadModelInterface(UserContext userContext)
            : base(userContext)
        {   
        }

        public CheckMobytUserStatusResult CheckMobytUserStatus(string mobytID)
        {
            CheckMobytUserStatusResult result = new CheckMobytUserStatusResult();

            var getCreditUrl = ConfigurationManager.AppSettings["Sms.Mobyt.GetCreditUrl"];

            //Credit
            var url = string.Format("{0}/{1}", baseUrl, getCreditUrl);
            var parameters = string.Format("smsusername={0}&smspassword={1}&u_id={2}", usr, pwd, mobytID);
            var retVal = MobytRequest(url, "POST", "8000", parameters);
            if (retVal.ToLower().Contains("ok"))
            {
                result.Success = true;
                result.Enabled = true;

                var strCredito = retVal.Replace("OK", "").Trim();
                var credito = 0M;
                if (Decimal.TryParse(strCredito, NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo,  out credito))
                    result.Credit = credito;

            }
            else if (retVal.ToLower().Contains("ko"))
            {
                retVal = retVal.Replace("KO", "").Trim();
                switch (retVal)
                {
                    case "Utente non trovato":
                        result.Success = true;
                        result.Enabled = false;
                        break;
                    default:
                        result.Success = false;
                        result.Enabled = true;
                        result.ErrorMessage = retVal;
                        break;
                }
            }

            return result;
        }

        /// <summary>
        /// Attivazione / Disattivazione clienti tramite richiesta POST HTTP
        /// </summary>
        /// <param name="mobytId">Identificativo univoco utente</param>
        /// <returns></returns>
        public BlockMobytUserResult BlockMobytProfile(string mobytId)
        {
            var result = new BlockMobytUserResult();

            var blockAccountUrl = ConfigurationManager.AppSettings["Sms.Mobyt.BlockAccountUrl"];
            var url = string.Format("{0}/{1}", baseUrl, blockAccountUrl);
            //• active → 0 = disattivato / 1 = attivo
            var parameters = string.Format("smsusername={0}&smspassword={1}&u_id={2}&active=0", usr, pwd, mobytId);
            var retVal = MobytRequest(url, "POST", "8000", parameters);

            if (retVal.ToLower().Contains("ok"))
            {
                result.Success = true;
                result.Enabled = false;

                var strStatus = retVal.Replace("OK", "").Trim();
                if (strStatus.Equals("attivo"))
                {
                    result.Enabled = true;
                }

            }
            else if (retVal.ToLower().Contains("ko"))
            {
                retVal = retVal.Replace("KO", "").Trim();
                switch (retVal)
                {
                    case "Utente non trovato":
                        result.Success = false;
                        result.Enabled = false;
                        result.ErrorMessage = retVal;
                        break;
                    default:
                        result.Success = false;
                        result.Enabled = true;
                        result.ErrorMessage = retVal;
                        break;
                }
            }


            return result;
        }

        private string MobytRequest(string url, string method, string timeout, string parameters)
        {
            string retval = null;

            StreamWriter myWriter;
            StreamReader sr = null;

            WebRequest req = WebRequest.Create(url);
            req.Method = method;
            req.Timeout = Convert.ToInt32(timeout);
            req.ContentLength = parameters.Length;
            req.ContentType = "application/x-www-form-urlencoded";

            myWriter = new StreamWriter(req.GetRequestStream());
            myWriter.Write(parameters);
            myWriter.Close();

            WebResponse objResponse = req.GetResponse();
            sr = new StreamReader(objResponse.GetResponseStream());
            retval = sr.ReadToEnd();
            sr.Close();

            return retval;

        }


    }
}