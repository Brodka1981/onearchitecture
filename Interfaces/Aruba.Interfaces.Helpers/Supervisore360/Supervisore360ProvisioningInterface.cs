
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.PecAccountData;
using Aruba.ServiceReferences;
using Aruba.ServiceReferences.ExentricaSignUpService;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;

namespace Aruba.Interfaces.Helpers
{
    public class Supervisore360ProvisioningInterface
    {
        private string _pecProvisioningApiProxyUrl;
        private string _pecProvisioningAdminUser;
        private string _pecProvisioningAdminPswr;

        public Supervisore360ProvisioningInterface(string supervisore360ProvisioningApiProxyUrl, string supervisore360ProvisioningAdminUser, string supervisore360ProvisioningAdminPswr)
        {
            _pecProvisioningApiProxyUrl = supervisore360ProvisioningApiProxyUrl;
            _pecProvisioningAdminUser = supervisore360ProvisioningAdminUser;
            _pecProvisioningAdminPswr = supervisore360ProvisioningAdminPswr;
            ServiceManager.SetApplicationTls();
        }

        public PECProvisioningGetAccountDataResponse GetAccountData(string login, string domain, string requestIpAddress)
        {
            var getAccountDataUrl = $"{_pecProvisioningApiProxyUrl}?actionn=getAccountData&admin={_pecProvisioningAdminUser}&psw_admin={_pecProvisioningAdminPswr}&pw_name={login}&pw_domain={domain}&ip={requestIpAddress}";
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(new HttpMethod("GET"), getAccountDataUrl))
                {
                    var response = httpClient.GetAsync(getAccountDataUrl).Result;
                    var arrayOfItems = response.Content.ReadAsStringAsync().Result.Split(',');

                    var pECProvisioningGetAccountDataResponse = new PECProvisioningGetAccountDataResponse();
                    if (arrayOfItems.All(pair => pair.Contains("=")))
                    {
                        pECProvisioningGetAccountDataResponse.data = new PECProvisioningGetAccountDataResponseData();
                        foreach (var kvPair in arrayOfItems)
                        {
                            try
                            {
                                var key = kvPair.Split('=')?[0];
                                var value = kvPair.Split('=')?[1];
                                typeof(PECProvisioningGetAccountDataResponseData).GetProperty(key).SetValue(pECProvisioningGetAccountDataResponse.data, value);
                            }
                            catch { /*intentionally suppressed*/}
                        }
                    }
                    else
                    {
                        pECProvisioningGetAccountDataResponse.error = new PECProvisioningGetAccountDataResponseError();
                        pECProvisioningGetAccountDataResponse.error.code = arrayOfItems[0];
                        pECProvisioningGetAccountDataResponse.error.message = arrayOfItems[1];
                        pECProvisioningGetAccountDataResponse.error.errcodeblock = arrayOfItems[2];
                    }

                    return pECProvisioningGetAccountDataResponse;
                }
            }
            //return null;
        }
        public PECGetTitolareDataResponse GetTitolareData(string requestIpAddress, string codiceFiscale = null, string partitaIva = null, string idRiv = "Aruba")
        {
            var getAccountDataUrl = $"{_pecProvisioningApiProxyUrl}";

            var content = new List<KeyValuePair<string, string>>();
            content.Add(new KeyValuePair<string, string>("actionn", "getTitolareData"));
            content.Add(new KeyValuePair<string, string>("admin", _pecProvisioningAdminUser));
            content.Add(new KeyValuePair<string, string>("psw_admin", _pecProvisioningAdminPswr));
            content.Add(new KeyValuePair<string, string>("ip", requestIpAddress));
            content.Add(new KeyValuePair<string, string>("idRiv", idRiv));
            content.Add(new KeyValuePair<string, string>("PartitaIva", string.IsNullOrWhiteSpace(partitaIva) ? "NULL" : partitaIva));
            if (!string.IsNullOrEmpty(codiceFiscale))
            {
                content.Add(new KeyValuePair<string, string>("CodiceFiscale", codiceFiscale));
            }

            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(HttpMethod.Post, getAccountDataUrl) { Content = new FormUrlEncodedContent(content) })
                {
                    var response = httpClient.SendAsync(request).Result;
                    var stringItems = response.Content.ReadAsStringAsync().Result;
                    var arrayOfItems = SplitExentricaResult(stringItems);
                    var pECProvisioningGetAccountDataResponse = new PECGetTitolareDataResponse();
                    if (arrayOfItems.Any(pair => pair.Contains("=")))
                    {
                        pECProvisioningGetAccountDataResponse.data = new PECTitolareData();
                        foreach (var kvPair in arrayOfItems)
                        {
                            try
                            {
                                var key = kvPair.Split('=')?[0];
                                var value = kvPair.Split('=')?[1];
                                typeof(PECTitolareData).GetProperty(key).SetValue(pECProvisioningGetAccountDataResponse.data, value);
                            }
                            catch { /*intentionally suppressed*/}
                        }
                    }
                    else
                    {
                        pECProvisioningGetAccountDataResponse.error = new PECTitolareDataResponseCode();
                        pECProvisioningGetAccountDataResponse.error.code = arrayOfItems[0];
                        pECProvisioningGetAccountDataResponse.error.message = arrayOfItems[1];
                        pECProvisioningGetAccountDataResponse.error.errcodeblock = arrayOfItems[2];
                    }

                    return pECProvisioningGetAccountDataResponse;
                }
            }
            //return null;
        }
        public PECTitolareDataResponseCode SetTitolareDataById(string requestIpAddress, PECTitolareData data)
        {
            var getAccountDataUrl = $"{_pecProvisioningApiProxyUrl}";
            var content = MapDataSetTitolare(data, "setDatiTitolareById", requestIpAddress);

            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(HttpMethod.Post, getAccountDataUrl) { Content = new FormUrlEncodedContent(content) })
                {
                    var response = httpClient.SendAsync(request).Result;
                    var arrayOfItems = response.Content.ReadAsStringAsync().Result.Split(',');

                    var pECProvisioningGetAccountDataResponse = new PECTitolareDataResponseCode();

                    pECProvisioningGetAccountDataResponse.code = arrayOfItems[0];
                    pECProvisioningGetAccountDataResponse.message = arrayOfItems[1];
                    pECProvisioningGetAccountDataResponse.errcodeblock = arrayOfItems[2];

                    return pECProvisioningGetAccountDataResponse;
                }
            }
            //return null;
        }
        public PECTitolareDataResponseCode SetTitolareByIdMovingMailboxData(string requestIpAddress, PECTitolareData data)
        {
            var getAccountDataUrl = $"{_pecProvisioningApiProxyUrl}";

            var content = MapDataSetTitolare(data, "setDatiTitolareByIdMovingMailbox", requestIpAddress);

            StringBuilder sbQueryString = new StringBuilder();
            foreach (var item in content)
            {
                sbQueryString.Append(String.Format("{0}={1}&", item.Key, item.Value));
            }
            string queryString = sbQueryString.ToString().TrimEnd('&');
            using (var httpClient = new HttpClient())
            {
                using (var request = new HttpRequestMessage(HttpMethod.Get, $"{getAccountDataUrl}?{queryString}"))
                {
                    var response = httpClient.SendAsync(request).Result;
                    var arrayOfItems = response.Content.ReadAsStringAsync().Result.Split(',');

                    var pECProvisioningGetAccountDataResponse = new PECTitolareDataResponseCode();


                    pECProvisioningGetAccountDataResponse.code = arrayOfItems[0];
                    pECProvisioningGetAccountDataResponse.message = arrayOfItems[1];
                    pECProvisioningGetAccountDataResponse.errcodeblock = arrayOfItems[2];

                    return pECProvisioningGetAccountDataResponse;
                }
            }
            //return null;
        }

        #region Private Method


        /// <summary>
        /// Metodo per splittare il valore di ritorno della cgi di Exentrica
        /// </summary>
        /// <param name="Result">Valore ritornato da Exentrica</param>
        /// <returns></returns>
        private string[] SplitExentricaResult(string Result, string SplitString = null)
        {
            SplitString = string.IsNullOrEmpty(SplitString) ? "," : SplitString;
            List<string> mySplit = Result.Split(new string[] { SplitString }, StringSplitOptions.None).ToList();
            if (mySplit != null && mySplit.Count > 0)
                return mySplit.Select(c => c.Replace("###", string.Empty)).ToArray();
            else
                return null;
        }
        private List<KeyValuePair<string, string>> MapDataSetTitolare(PECTitolareData data, string action, string requestIpAddress)
        {
            var content = new List<KeyValuePair<string, string>>();
            content.Add(new KeyValuePair<string, string>("actionn", action));
            content.Add(new KeyValuePair<string, string>("admin", _pecProvisioningAdminUser));
            content.Add(new KeyValuePair<string, string>("psw_admin", _pecProvisioningAdminPswr));
            content.Add(new KeyValuePair<string, string>("ip", requestIpAddress));
            content.Add(new KeyValuePair<string, string>("idtitolare", data.IDTitolare));
            if (!string.IsNullOrEmpty(data.Cognome))
                content.Add(new KeyValuePair<string, string>("Cognome", data.Cognome));
            if (!string.IsNullOrEmpty(data.Nome))
                content.Add(new KeyValuePair<string, string>("Nome", data.Nome));
            if (!string.IsNullOrEmpty(data.CodiceFiscale))
                content.Add(new KeyValuePair<string, string>("CodiceFiscale", data.CodiceFiscale));
            if (!string.IsNullOrEmpty(data.PartitaIva))
                content.Add(new KeyValuePair<string, string>("PartitaIva", data.PartitaIva));
            if (!string.IsNullOrEmpty(data.RagioneSociale))
                content.Add(new KeyValuePair<string, string>("RagioneSociale", data.RagioneSociale));
            if (!string.IsNullOrEmpty(data.FormaGiuridica))
            {
                string _formaGiuridica;
                int _formaGiuridicaInt;
                int.TryParse(data.FormaGiuridica, out _formaGiuridicaInt);
                PecFormaGioridica FormaGiuridicaEnum = (PecFormaGioridica)_formaGiuridicaInt;
                _formaGiuridica = FormaGiuridicaEnum.ToString();
                if (FormaGiuridicaEnum == PecFormaGioridica.DITTA_INDIVIDUALE ||
                    FormaGiuridicaEnum == PecFormaGioridica.LIBERO_PROFESSIONISTA
                    || FormaGiuridicaEnum == PecFormaGioridica.PERSONA_FISICA)
                    content.Add(new KeyValuePair<string, string>("FormaGiuridica", _formaGiuridica));
            }
            if (!string.IsNullOrEmpty(data.Indirizzo))
                content.Add(new KeyValuePair<string, string>("Indirizzo", data.Indirizzo));
            if (!string.IsNullOrEmpty(data.Provincia))
                content.Add(new KeyValuePair<string, string>("Provincia", data.Provincia));
            if (!string.IsNullOrEmpty(data.Loc))
                content.Add(new KeyValuePair<string, string>("Localita", data.Loc));
            if (!string.IsNullOrEmpty(data.Cap))
                content.Add(new KeyValuePair<string, string>("Cap", data.Cap));
            if (!string.IsNullOrEmpty(data.Nazione))
                content.Add(new KeyValuePair<string, string>("Nazione", data.Nazione));
            if (!string.IsNullOrEmpty(data.Email))
                content.Add(new KeyValuePair<string, string>("Email", data.Email));
            if (!string.IsNullOrEmpty(data.Telefono))
                content.Add(new KeyValuePair<string, string>("Telefono", data.Telefono));
            if (!string.IsNullOrEmpty(data.Cellulare))
                content.Add(new KeyValuePair<string, string>("Cellulare", data.Cellulare));
            if (!string.IsNullOrEmpty(data.Fax))
                content.Add(new KeyValuePair<string, string>("Fax", data.Fax));
            if (!string.IsNullOrEmpty(data.IDRiferimentoEsterno))
                content.Add(new KeyValuePair<string, string>("IDRifExt", data.IDRiferimentoEsterno));
            if (!string.IsNullOrEmpty(data.AssignedTo))
                content.Add(new KeyValuePair<string, string>("idRiv", data.AssignedTo));
            return content;

        }


        #endregion
    }
}
