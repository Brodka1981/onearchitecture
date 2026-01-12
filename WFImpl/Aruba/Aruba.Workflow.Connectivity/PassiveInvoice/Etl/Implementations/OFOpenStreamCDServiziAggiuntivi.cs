using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations
{
    public class OFOpenStreamCDServiziAggiuntivi : IPassiveInvoiceEtl
    {
        private const string DateFormat = "dd-MM-yyyy";
        private const DateTimeStyles DateStyle = DateTimeStyles.AssumeLocal;
        private const NumberStyles NumberStyle = NumberStyles.Float;

        private const string Column_ResourceId = "ID Risorsa";
        private const string Column_StartActivation = "Data Attivazione voce di fatturazione";
        private const string Column_EndActivation = "Data Cessazione voce di fatturazione";
        private const string Column_Subject = "Oggetto di fatturazione";
        private const string Column_Quantity = "Quantità";
        private const string Column_UnitPrice = "Importo (€)";

        internal readonly List<string> columnNames;
        internal Func<byte[], ITableReader> tableReaderFactory;

        public IReadOnlyList<string> Columns => columnNames.AsReadOnly();

        public OFOpenStreamCDServiziAggiuntivi()
        {
            columnNames = new List<string>
            {
                "Città",
                "Codice Ordine Operatore",
                "Codice ordine OF",
                Column_ResourceId,
                "Tipologia Servizio",
                "Data Attivazione del Servizio",
                Column_StartActivation,
                Column_EndActivation,
                "Data Cessazione del Servizio",
                "Tipologia apparato",
                "Vertical Operator",
                Column_Subject,
                "Tipo apparato",
                "Promozione",
                "Codice Progetto Speciale",
                "Cluster Promozione",
                Column_Quantity,
                Column_UnitPrice
            };

            tableReaderFactory = (fileContent) => new ExcelReader(fileContent, columnNames);
        }

        public ValidateResult Validate(ValidateModel inputModel)
        {
            var result = new ValidateResult();

            // Lettura file
            using (var reader = tableReaderFactory(inputModel?.FileContent))
            {
                try
                {
                    // Verifica che tutte le colonne esistano
                    if (!reader.PrepareReader())
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Colonne mancanti nel file"));
                        return result;
                    }
                }
                catch (InvalidFileException)
                {
                    result.Errors.Add(ValidateErrorDetail.FromDefaults("Formato file non valido. Richiesto Excel."));
                    return result;
                }

                // Recupero di tutte le righe
                result.TotalLines = reader.GetRowCount();

                // Per ciascuna riga
                var runningTotal = 0M;
                int numberRowHeader = 1;
                for (int i = 0; i < result.TotalLines; i++)
                {
                    var lineData = reader.ReadRow(i);
                    var hasError = false;

                    if (string.IsNullOrEmpty(lineData[Column_ResourceId]))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("ID Risorsa vuoto", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    DateTime periodStart;
                    if (!DateTime.TryParseExact(lineData[Column_StartActivation], DateFormat, Constants.CurrentCulture, DateStyle, out periodStart))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la data di inizio competenza (Formato dd-MM-yyyy)", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    DateTime? periodEnd;
                    if (!DateTimeParseHelper.TryParseExact(lineData[Column_EndActivation], DateFormat, Constants.CurrentCulture, DateStyle, out periodEnd))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la data di fine competenza (Formato dd-MM-yyyy)", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (periodEnd.HasValue && periodEnd != DateTime.MinValue && periodEnd < periodStart)
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("La data di fine competenza è minore della data di inizio competenza", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (string.IsNullOrEmpty(lineData[Column_Subject]))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Oggetto di fatturazione vuoto", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    int quantity;
                    if (!int.TryParse(lineData[Column_Quantity], NumberStyle, Constants.CurrentCulture, out quantity))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la quantità", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (quantity <= 0)
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("La quantità non ha un valore valido", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    decimal unitPrice;
                    if (!decimal.TryParse(lineData[Column_UnitPrice], NumberStyle, Constants.CurrentCulture, out unitPrice))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere l'importo", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (hasError)
                        continue;

                    runningTotal += quantity * unitPrice;
                }

                // TBD: Verificare totale con fattura + controlli con IVA
            }

            result.IsFileValid = !result.Errors.Any();
            return result;
        }

        public ParseResult Parse(ParseModel inputModel)
        {
            var result = new ParseResult();

            // Lettura file
            using (var reader = tableReaderFactory(inputModel?.FileContent))
            {
                if (!reader.PrepareReader())
                {
                    result.ErrorDescription = "File non valido";
                    return result;
                }

                var totalLines = reader.GetRowCount();

                // Per ciascuna riga
                for (int i = 0; i < totalLines; i++)
                {
                    var lineData = reader.ReadRow(i);
                    var parsedData = new ParseRow(lineData);
                    result.Rows.Add(parsedData);

                    // Recupero dati dalla riga
                    parsedData.Normalized.ResourceId = lineData[Column_ResourceId];
                    parsedData.Normalized.PeriodStart = DateTime.ParseExact(lineData[Column_StartActivation], DateFormat, Constants.CurrentCulture, DateStyle);
                    parsedData.Normalized.PeriodEnd = DateTimeParseHelper.ParseExact(lineData[Column_EndActivation], DateFormat, Constants.CurrentCulture, DateStyle);
                    parsedData.Normalized.Description = lineData[Column_Subject];
                    parsedData.Normalized.Quantity = int.Parse(lineData[Column_Quantity], NumberStyle, Constants.CurrentCulture);
                    parsedData.Normalized.UnitPrice = decimal.Parse(lineData[Column_UnitPrice], NumberStyle, Constants.CurrentCulture);

                    // Calcolo valori
                    parsedData.Normalized.TotalPrice = parsedData.Normalized.Quantity * parsedData.Normalized.UnitPrice;
                }
            }

            result.IsSuccess = true;
            return result;
        }
    }
}
