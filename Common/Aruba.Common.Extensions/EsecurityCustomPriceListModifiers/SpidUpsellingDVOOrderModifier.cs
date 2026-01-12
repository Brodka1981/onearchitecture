using Aruba.Business.ReadModel;
using Aruba.Common.Extensions.DTO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Common.Extensions.EsecurityCustomPriceListModifiers
{
    public class SpidUpsellingDVOOrderModifier
    {
        public const string SPID_IDENTITY_LEGAL_PRODUCT_CODE = "SPID_IDENTITY_LEGAL";
        public const string SPID_IDENTITY_INDIVIDUAL_PRODUCT_CODE = "SPID_IDENTITY_INDIVIDUAL";
        public const string SPID_IDENTITY_PROFESSIONAL_PRODUCT_CODE = "SPID_IDENTITY_PROFESSIONAL";
        public const string SPID_IDENTITY_MINORI_PRODUCT_CODE = "SPID_IDENTITY_UNDERAGE";

        // Identifications
        private readonly string SPID_IDENTIFITACTION_CIE = ConfigurationManager.AppSettings["Spid.Identification_cie"];
        private readonly string SPID_IDENTIFITACTION_CNS = ConfigurationManager.AppSettings["Spid.Identification_cns"];
        private readonly string SPID_IDENTIFITACTION_SIGNATURE = ConfigurationManager.AppSettings["Spid.Identification_signature"];
        private readonly string SPID_IDENTIFITACTION_REMOTE_SIGNATURE = ConfigurationManager.AppSettings["Spid.Identification_remote_signature"];
        private readonly string SPID_IDENTIFITACTION_SPID_PERSONAL = ConfigurationManager.AppSettings["Spid.Identification_spid_personal"];
        private readonly string SPID_IDENTIFITACTION_DVO = ConfigurationManager.AppSettings["Spid.ProductCodeDeVisu"];


        /// <summary>
        /// Return new price for upselling dvo depending on first order identification type
        /// </summary>
        /// <param name="input"></param>
        /// <param name="UpsellingIdentificationCode"></param>
        /// <param name="identityIdentificationCode"></param>
        /// <returns></returns>
        public decimal? ApplyModifier(decimal modifierPrice, string upsellingIdentificationCode, string IdentityIdentificationCode,string identityTypeCode)
        {
            // SOLO DVO
            if (upsellingIdentificationCode.Equals(SPID_IDENTIFITACTION_DVO,StringComparison.InvariantCultureIgnoreCase) && IsPaidIdentificationType(identityTypeCode, IdentityIdentificationCode))
            {
                return modifierPrice;
            }

            return null;
        }

        /// <summary>
        /// STESSA CONFIGURAZIONE IN ONECART
        /// </summary>
        /// <param name="identityTypeCode"></param>
        /// <param name="identificationTypeCode"></param>
        /// <returns></returns>
        private bool IsPaidIdentificationType(string identityTypeCode, string identificationTypeCode)
        {
            // CONFIGURAZIONE ATTUALE DEI RICONOSCIMENTI A PAGAMENTO
            // SE VARIA LA RICHIESTA VA MODIFICATO
            // TODO valutare se possibile recuperare il dato dalla tabella items dell'ordine associato all'identità

            switch (identityTypeCode)
            {
                case SPID_IDENTITY_INDIVIDUAL_PRODUCT_CODE:
                    return new string[] { SPID_IDENTIFITACTION_CIE, SPID_IDENTIFITACTION_DVO, SPID_IDENTIFITACTION_SIGNATURE, SPID_IDENTIFITACTION_REMOTE_SIGNATURE }.Contains(identificationTypeCode);
                case SPID_IDENTITY_LEGAL_PRODUCT_CODE:
                    return new string[] { SPID_IDENTIFITACTION_DVO }.Contains(identificationTypeCode);
                case SPID_IDENTITY_MINORI_PRODUCT_CODE:
                    return new string[] { SPID_IDENTIFITACTION_CIE, SPID_IDENTIFITACTION_DVO }.Contains(identificationTypeCode);
                case SPID_IDENTITY_PROFESSIONAL_PRODUCT_CODE:
                    return new string[] { SPID_IDENTIFITACTION_DVO }.Contains(identificationTypeCode);
                default:
                    return false;
            }

        }

    }
}
