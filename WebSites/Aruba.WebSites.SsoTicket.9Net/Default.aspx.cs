using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Aruba.WebSites.SsoTicket._9Net
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //recupero dati in post
            try
            {
                string username = "", token = "", ipRequest = "";
                int companyId = 0;
                if (!string.IsNullOrEmpty(Request["username"]) && !string.IsNullOrEmpty(Request["usertoken"]) && !string.IsNullOrEmpty(Request["iprequest"])
                    && !string.IsNullOrEmpty(Request["companyid"]))
                {
                    username = Request["username"];
                    token = Request["usertoken"];
                    ipRequest = Request["iprequest"];
                    companyId = Convert.ToInt32(Request["companyid"]);

                    Autenticate.Logger.LogInfo("username: " + username + "; token: " + token + "; iprequest: " + ipRequest + "; companyid: " + companyId);

                    string clearToken = Decrypt(token);
                    if (!string.IsNullOrEmpty(clearToken))
                    {
                        Autenticate.Logger.LogInfo("clearToken: " + clearToken);

                        Session["username"] = username;
                        Session["usertoken"] = token;
                        ipRequest = Request["iprequest"];
                        companyId = Convert.ToInt32(Request["companyid"]);

                        Response.Redirect("default.aspx", false);
                        return;
                    }
                }
                else if (Session["username"] != null && Session["usertoken"] != null)
                {
                    pnlForm.Visible = true;
                    return;
                }
            }
            catch (ThreadAbortException)
            {
                //dovuto al redirect
            }
            catch (Exception)
            {

            }
            //se l'autenticazione non è riuscita o ci sono stati errori mostro un messaggio di errore
            Response.Redirect("Error.aspx", false);
        }

        protected void Timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (Session["username"] != null && Session["usertoken"] != null && !string.IsNullOrEmpty(Request["iprequest"])
                    && !string.IsNullOrEmpty(Request["companyid"]))
                {
                    string clearToken = Decrypt(Session["usertoken"].ToString());
                    if (!string.IsNullOrEmpty(clearToken))
                    {

                        Timer1.Interval = 99999999;
                        //validazione valori in ingresso
                        string ipRequest = Request["iprequest"];
                        int companyId = Convert.ToInt32(Request["companyid"]);
                        if (Autenticate.AuthenticateCredentials(Session["username"].ToString(), clearToken, ipRequest, companyId))
                        {
                            Response.Redirect(ConfigurationManager.AppSettings["Smartertracks.RedirectionURL"], false);
                            return;
                        }
                    }
                }
            }
            catch (ThreadAbortException exr)
            {
                //dovuto al redirect
                Autenticate.Logger.LogError("ex-default " + exr.Message);
            }
            catch (Exception)
            {

            }

            //se l'autenticazione non è riuscita o ci sono stati errori mostro un messaggio di errore
            Response.Redirect("Error.aspx", false);
        }

        private string Decrypt(string cryptedToken)
        {
            return cryptedToken;


            string token = this.ToString(Convert.FromBase64String(HttpUtility.UrlDecode(cryptedToken)));
            string decryptedToken = Aruba.FrameWork.Utility.CryptographyService.Decrypt(token, ConfigurationManager.AppSettings["EncryptDecryptKey"], ConfigurationManager.AppSettings["EncryptDecryptVector"]);
            if (!string.IsNullOrEmpty(decryptedToken))
            {
                string[] vectSplit = decryptedToken.Split('|');

                if (vectSplit.Length == 2)
                {
                    //verifico che la data sia corretta
                    if (DateTime.Now.Subtract(DateTime.ParseExact(vectSplit[1], "dd/MM/yyyy-HH:mm:ss", CultureInfo.InvariantCulture)).TotalMinutes < 5)
                        return vectSplit[0];
                }
            }
            return string.Empty;
        }

        private string ToString(byte[] bytes)
        {
            System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
            return encoding.GetString(bytes);
        }
    }
}