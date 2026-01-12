using Aruba.Business.ReadModel;
using System.Linq;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public static class AnagraficaUtility
    {
        /// <summary>
        /// Valida il codice fiscale
        /// </summary>
        /// <param name="cf"></param>
        /// <returns></returns>
        private static bool IsValidCfPersona(string cf)
        {
            return cf != null && cf.Length == 16 && cf.All(c => char.IsLetterOrDigit(c));
        }

        /// <summary>
        /// Valida la partita iva
        /// </summary>
        /// <param name="piva"></param>
        /// <returns></returns>
        private static bool IsValidPiva(string piva)
        {
            return piva != null && piva.Length == 11 && piva.All(char.IsDigit);
        }

        /// <summary> 
        /// Valida il codice fiscale di un'azienda
        /// </summary>
        /// <param name="cf"></param>
        /// <returns></returns>
        private static bool IsValidCfAzienda(string cf)
        {
            return cf != null && cf.Length == 11 && cf.All(char.IsDigit);
        }

        /// <summary>
        /// controlla se l'anagrafica è di tipo persona fisica
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        public static bool IsPersonaFisica(AnagraficaExtended a)
        {
            return !string.IsNullOrEmpty(a.Anagrafica.Nome) &&
                   !string.IsNullOrEmpty(a.Anagrafica.CognomeRs) &&
                   IsValidCfPersona(a.Anagrafica.CodiceFiscale) &&
                   string.IsNullOrEmpty(a.Anagrafica.PartitaIva) &&
                   string.IsNullOrEmpty(a.DatiAggiuntivi != null ? a.DatiAggiuntivi.Cognome : null);
        }

        /// <summary>
        /// controlla se l'anagrafica è di tipo libero professionista
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        public static bool IsLiberoProfessionista(AnagraficaExtended a)
        {
            return !string.IsNullOrEmpty(a.Anagrafica.Nome) &&
                   !string.IsNullOrEmpty(a.Anagrafica.CognomeRs) &&
                   IsValidCfPersona(a.Anagrafica.CodiceFiscale) &&
                   IsValidPiva(a.Anagrafica.PartitaIva) &&
                   string.IsNullOrEmpty(a.DatiAggiuntivi != null ? a.DatiAggiuntivi.Cognome : null);
        }

        /// <summary>
        /// controlla se l'anagrafica è di tipo azienda
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        public static bool IsAzienda(AnagraficaExtended a)
        {
            bool pivaOk = IsValidPiva(a.Anagrafica.PartitaIva);
            bool cfOk = IsValidCfAzienda(a.Anagrafica.CodiceFiscale) && a.Anagrafica.CodiceFiscale == a.Anagrafica.PartitaIva;
            bool cfNull = string.IsNullOrEmpty(a.Anagrafica.CodiceFiscale);

            return string.IsNullOrEmpty(a.Anagrafica.Nome) &&
                   !string.IsNullOrEmpty(a.Anagrafica.CognomeRs) &&
                   pivaOk && (cfOk || cfNull) &&
                   string.IsNullOrEmpty(a.DatiAggiuntivi != null ? a.DatiAggiuntivi.Cognome : null);
        }

        /// <summary>
        /// controlla se l'anagrafica è di tipo ditta individuale
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        public static bool IsDittaIndividuale(AnagraficaExtended a)
        {
            bool common = IsValidCfPersona(a.Anagrafica.CodiceFiscale) && IsValidPiva(a.Anagrafica.PartitaIva);
            if (!common) return false;

            bool case1 = !string.IsNullOrEmpty(a.Anagrafica.Nome) &&
                         !string.IsNullOrEmpty(a.Anagrafica.CognomeRs) &&
                         !string.IsNullOrEmpty(a.DatiAggiuntivi != null ? a.DatiAggiuntivi.Cognome : null);

            bool case2 = string.IsNullOrEmpty(a.Anagrafica.Nome) &&
                         !string.IsNullOrEmpty(a.Anagrafica.CognomeRs) &&
                         string.IsNullOrEmpty(a.DatiAggiuntivi != null ? a.DatiAggiuntivi.Cognome : null);

            return case1 || case2;
        }

        /// <summary>
        /// controlla se l'anagrafica è di tipo pubblica amministrazione
        /// </summary>
        /// <param name="a"></param>
        /// <returns></returns>
        public static bool IsPubblicaAmministrazione(AnagraficaExtended a)
        {
            bool cfOk = IsValidCfAzienda(a.Anagrafica.CodiceFiscale);
            bool pivaOk = IsValidPiva(a.Anagrafica.PartitaIva);
            bool cfCond = cfOk || (string.IsNullOrEmpty(a.Anagrafica.CodiceFiscale) && pivaOk);
            bool pivaCond = pivaOk || (string.IsNullOrEmpty(a.Anagrafica.PartitaIva) && cfOk);

            return string.IsNullOrEmpty(a.Anagrafica.Nome) &&
                   !string.IsNullOrEmpty(a.Anagrafica.CognomeRs) &&
                   cfCond && pivaCond &&
                   string.IsNullOrEmpty(a.DatiAggiuntivi != null ? a.DatiAggiuntivi.Cognome : null);
        }
    }
}