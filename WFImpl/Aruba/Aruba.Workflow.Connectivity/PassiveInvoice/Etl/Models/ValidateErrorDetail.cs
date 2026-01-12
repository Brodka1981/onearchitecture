using Aruba.Business.DTO.Enums;
using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models
{
    public class ValidateErrorDetail
    {
        public int? LineNumber { get; set; }
        public string Description { get; set; }
        public PassiveInvoiceEtlErrorMessages? ErrorCode { get; set; }
        private static Dictionary<string, PassiveInvoiceEtlErrorMessages> ErrorCodes { get; set; }

        static ValidateErrorDetail()
        {
            ErrorCodes = new Dictionary<string, PassiveInvoiceEtlErrorMessages>()
            {
                {"COLONNE MANCANTI NEL FILE", PassiveInvoiceEtlErrorMessages.ColonneMancantiNelFile},
                {"FORMATO FILE NON VALIDO. RICHIESTO CSV.", PassiveInvoiceEtlErrorMessages.FormatoFileNonValidoRichiestoCsv},
                {"ID E2E VUOTO", PassiveInvoiceEtlErrorMessages.IdE2EVuoto},
                {"IMPOSSIBILE LEGGERE LA DATA DI INIZIO COMPETENZA (FORMATO DD-MM-YYYY)", PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoDdMmYyyy},
                {"IMPOSSIBILE LEGGERE LA DATA DI FINE COMPETENZA (FORMATO DD-MM-YYYY)", PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiFineCompetenzaFormatoDdMmYyyy},
                {"DESCRIZIONE VUOTA", PassiveInvoiceEtlErrorMessages.DescrizioneVuota},
                {"IMPOSSIBILE LEGGERE L'IMPORTO", PassiveInvoiceEtlErrorMessages.ImpossibileLeggereImporto},
                {"RISORSA VUOTO", PassiveInvoiceEtlErrorMessages.RisorsaVuoto},
                {"IMPOSSIBILE LEGGERE LA DATA DI INIZIO COMPETENZA (FORMATO YYYY-MM-DD)", PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoYyyyMmDd},
                {"IMPOSSIBILE LEGGERE LA DATA DI FINE COMPETENZA (FORMATO YYYY-MM-DD)", PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiFineCompetenzaFormatoYyyyMmDd},
                {"IMPOSSIBILE LEGGERE LA QUANTITÀ", PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità},
                {"FORMATO FILE NON VALIDO. RICHIESTO EXCEL.", PassiveInvoiceEtlErrorMessages.FormatoFileNonValidoRichiestoExcel},
                {"ID RISORSA VUOTO", PassiveInvoiceEtlErrorMessages.IdRisorsaVuoto},
                {"OGGETTO DI FATTURAZIONE VUOTO", PassiveInvoiceEtlErrorMessages.OggettoDiFatturazioneVuoto},
                {"IMPORTO (€)", PassiveInvoiceEtlErrorMessages.ImportoEuro},
                {"IMPOSSIBILE LEGGERE LA DATA INTERVENTO", PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataIntervento},
                {"CONTRIBUTO UNA TANTUM FORMATO ERRATO", PassiveInvoiceEtlErrorMessages.ContributoUnaTantumFormatoErrato},
                {"LA DATA DI FINE COMPETENZA È MINORE DELLA DATA DI INIZIO COMPETENZA", PassiveInvoiceEtlErrorMessages.DataDiFineMinoreDellaDataDiInizio },
                {"LA QUANTITÀ NON HA UN VALORE VALIDO", PassiveInvoiceEtlErrorMessages.QuantitàNonValida },
                {"L'IMPORTO NON HA UN VALORE VALIDO", PassiveInvoiceEtlErrorMessages.ImportoNonValido },
                {"CONTRIBUTO UNA TANTUM NON HA UN VALORE VALIDO", PassiveInvoiceEtlErrorMessages.ContributoUnaTantumNonValido }
            };
        }

        public ValidateErrorDetail(string description)
        {
            LineNumber = null;
            Description = description;
            ErrorCode = null;
        }

        public ValidateErrorDetail(int lineNumber, string description)
        {
            LineNumber = lineNumber;
            Description = description;
            ErrorCode = null;
        }

        public static ValidateErrorDetail FromDefaults(string description, int? lineNumber = null)
        {
            ValidateErrorDetail result = new ValidateErrorDetail(description);

            description = description.ToUpper()
                .Trim();

            if (ErrorCodes.ContainsKey(description))
            {
                result.ErrorCode = ErrorCodes[description];
            }

            if (lineNumber != null)
            {
                result.LineNumber = lineNumber;
            }

            return result;
        }
    }
}
