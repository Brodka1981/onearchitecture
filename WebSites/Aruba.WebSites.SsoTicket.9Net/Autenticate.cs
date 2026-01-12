using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Configuration;
using Aruba.ServiceReferences;


public static class Autenticate
{
    public static Aruba.FrameWork.Utility.Log.FileLoggerMultiThread Logger = new Aruba.FrameWork.Utility.Log.FileLoggerMultiThread("SsoTicket");
    /// <summary>
    /// Utilizza il metodo AuthenticateCredentials del ws ArubaLoginProvider per validare le credenziali passate in input
    /// </summary>
    /// <param name="Username"></param>
    /// <param name="Password"></param>
    /// <returns></returns>
    public static bool AuthenticateCredentials(string username, string ssoToken, string ipRequest, int companyID)
    {
        return true;
        /*
         * COOMMENTED FOR DEPLOY TEST.
         * 
         * 
        bool outcome = false;

        ServiceManager serviceManager = new ServiceManager();
        var cerberoService = serviceManager.GetCerberoService();

        var response = cerberoService.CheckUserSsoToken(new Aruba.ServiceReferences.CerberoService.CheckUserSsoTokenRequest()
            {
                UserName = username,
                SsoToken = ssoToken,
                IPRequest = ipRequest,
            },
            companyID);

        if (response.ResponseResult.Success)
        {
            CreateCookie(username);
            outcome = true;
        }
        else
        {
            Logger.LogError("KO Cerbero CheckUserSsoToken" + response.ResponseResult.Message);
        }
         * */

        //using (ArubaLoginProvider.ArubaLoginProvider loginProvider = new ArubaLoginProvider.ArubaLoginProvider())
        //{

        //    ArubaLoginProvider.WebServiceResult resVal = loginProvider.AuthenticateCredentials(Username, Password);
        //    Logger.LogInfo("Esito ArubaLoginProvider: " + resVal.Success);

        //    if (resVal.Success)
        //    {
        //        CreateCookie(Username);
        //        outcome = true;
        //    }
        //    else
        //    {
        //        Logger.LogError("KO ArubaLoginProvider" + resVal.ResultMessage);
        //        if (resVal.ExceptionInfo != null) Logger.LogError(resVal.ExceptionInfo.Message + ";" + resVal.ExceptionInfo.StackTrace);
        //    }
        //}
        //
        //return outcome;
    }

    /// <summary>
    /// Crea i cookies necessari all'autenticazione su smartertracks e per la preselezione della categoria "Cloud" per il nuovo ticket
    /// </summary>
    /// <param name="Username"></param>
    public static void CreateCookie(string Username)
    {
        try
        {
            //Creo il cookie di sessione asp.net per propagare le credenziali a smartertracks
            FormsAuthentication.SetAuthCookie(Username, false);

            //Modifico il dominio per assicurarmi che il cookie sia leggibile anche dal sito ticket.aruba.it
            //HttpCookie ck = HttpContext.Current.Request.Cookies[".ASPXAUTH"];
            //ck.Domain = ConfigurationManager.AppSettings["Cookie.DomaintoUse"];
            //HttpContext.Current.Response.Cookies.Add( ck );

            //Aggiungo un apposito cookie per la preselezione della categoria di ticket "assistenza.9net.it"
            HttpCookie preselCk = new HttpCookie("preselection");
            preselCk.Domain = ConfigurationManager.AppSettings["Cookie.DomaintoUse"];
            preselCk.Values.Add("assistenza.9net.it", DateTime.Now.Ticks.ToString()); // TO DO: Verificare che vada bene il valore
            preselCk.Expires = DateTime.Now.AddHours(24);
            HttpContext.Current.Response.Cookies.Add(preselCk);
        }
        catch (Exception ex)
        {
            Logger.LogError("ex-CreateCookie " + ex.Message);
        }
    }
}