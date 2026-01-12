using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations
{
    public class MNFatturaUnica : IPassiveInvoiceEtl
    {
        private const string DateFormat = "yyyy-MM-dd";
        private const DateTimeStyles DateStyle = DateTimeStyles.AssumeLocal;
        private const NumberStyles NumberStyle = NumberStyles.Float;

        private const string Column_ResourceId = "risorsa";
        private const string Column_Data = "data";
        private const string Column_StartActivation = "inizio_periodo";
        private const string Column_EndActivation = "fine_periodo";
        private const string Column_Subject = "descr_prodotto";
        private const string Column_Quantity = "quantita";
        private const string Column_UnitPrice = "importo";

        internal readonly List<string> columnNames;
        internal Func<byte[], ITableReader> tableReaderFactory;

        public IReadOnlyList<string> Columns => columnNames.AsReadOnly();

        public MNFatturaUnica()
        {
            columnNames = new List<string>
            {
                Column_Data,
                Column_Subject,
                Column_ResourceId,
                "dettagli",
                "note_cliente",
                Column_StartActivation,
                Column_EndActivation,
                Column_Quantity,
                Column_UnitPrice,
                "valuta",
                "rivenditore",
                "userid"
            };

            tableReaderFactory = (fileContent) => new CsvReader(fileContent, columnNames);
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
                    result.Errors.Add(ValidateErrorDetail.FromDefaults("Formato file non valido. Richiesto Csv."));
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
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Risorsa vuoto", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    DateTime periodStart = new DateTime();
                    if (!string.IsNullOrEmpty(lineData[Column_StartActivation]))
                    {
                        if (!DateTime.TryParseExact(lineData[Column_StartActivation], DateFormat, Constants.CurrentCulture, DateStyle, out periodStart))
                        {
                            result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la data di inizio competenza (Formato yyyy-MM-dd)", numberRowHeader + i + 1));
                            hasError = true;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(lineData[Column_Data]))
                        {
                            if (!DateTime.TryParseExact(lineData[Column_Data].Substring(0, 10), DateFormat, Constants.CurrentCulture, DateStyle, out periodStart))
                            {
                                result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la data di inizio competenza (Formato yyyy-MM-dd)", numberRowHeader + i + 1));
                                hasError = true;
                            }
                        }
                        else
                        {
                            result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la data di inizio competenza (Formato yyyy-MM-dd)", numberRowHeader + i + 1));
                            hasError = true;
                        }
                    }

                    DateTime? periodEnd;
                    if (!DateTimeParseHelper.TryParseExact(lineData[Column_EndActivation], DateFormat, Constants.CurrentCulture, DateStyle, out periodEnd))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la data di fine competenza (Formato yyyy-MM-dd)", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (periodEnd.HasValue && periodEnd != DateTime.MinValue && periodEnd < periodStart)
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("La data di fine competenza è minore della data di inizio competenza", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (string.IsNullOrEmpty(lineData[Column_Subject]))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Descrizione vuota", numberRowHeader + i + 1));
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
                    if (!string.IsNullOrEmpty(lineData[Column_StartActivation]))
                    {
                        parsedData.Normalized.PeriodStart = DateTime.ParseExact(lineData[Column_StartActivation], DateFormat, Constants.CurrentCulture, DateStyle);
                    }
                    else
                    {
                        parsedData.Normalized.PeriodStart = DateTime.ParseExact(lineData[Column_Data].Substring(0, 10), DateFormat, Constants.CurrentCulture, DateStyle);
                    }
                    parsedData.Normalized.PeriodEnd = DateTimeParseHelper.ParseExact(lineData[Column_EndActivation], DateFormat, Constants.CurrentCulture, DateStyle);
                    parsedData.Normalized.Description = lineData[Column_Subject];
                    parsedData.Normalized.Quantity = int.Parse(lineData[Column_Quantity], NumberStyle, Constants.CurrentCulture);
                    parsedData.Normalized.UnitPrice = decimal.Parse(lineData[Column_UnitPrice], NumberStyle, Constants.CurrentCulture) / 100; //i valori inseriti in fattura sono in eurocentesimi

                    // Calcolo valori
                    parsedData.Normalized.TotalPrice = parsedData.Normalized.Quantity * parsedData.Normalized.UnitPrice;
                }
            }

            result.IsSuccess = true;
            return result;
        }
    }
}
