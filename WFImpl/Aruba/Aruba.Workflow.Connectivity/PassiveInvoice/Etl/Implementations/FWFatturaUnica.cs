using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations
{
    public class FWFatturaUnica : IPassiveInvoiceEtl
    {
        private const string DateFormat = "dd/MM/yyyy";
        private const DateTimeStyles DateStyle = DateTimeStyles.AssumeLocal;
        private const NumberStyles NumberStyle = NumberStyles.Float;

        private const string Column_ResourceId = "ID E2E";
        private const string Column_StartActivation = "Da";
        private const string Column_EndActivation = "A";
        private const string Column_Subject = "Descrizione";
        private const string Column_UnitPrice = "Importo";

        internal readonly List<string> columnNames;
        internal Func<byte[], ITableReader> tableReaderFactory;

        public IReadOnlyList<string> Columns => columnNames.AsReadOnly();

        public FWFatturaUnica()
        {
            columnNames = new List<string>
            {
                "Numero Fattura",
                "ID Logico",
                Column_ResourceId,
                "Codice Protocollo",
                "Codice Riga Ordine",
                "Codice Componente",
                "C/O Sede",
                "Sede A",
                "Sede B",
                "Sezione",
                Column_Subject,
                Column_StartActivation,
                Column_EndActivation,
                "Tipologia Spesa",
                Column_UnitPrice,
                "ID Macro Area",
                "Descrizione Macro Area",
                "Tipo Area",
                "Numero Clienti extra MCC",
                "Numero Clienti extra area LD",
                "Data attivazione linea",
                "ID Richiesta OLO"
            };

            tableReaderFactory = (fileContent) => new CsvReader(fileContent, columnNames, Encoding.GetEncoding(1252));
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
                int numberRowHeader = 2;
                for (int i = 0; i < result.TotalLines; i++)
                {
                    var lineData = reader.ReadRow(i);
                    var hasError = false;

                    DateTime periodStart;
                    if (!DateTime.TryParseExact(lineData[Column_StartActivation], DateFormat, Constants.ItalianCulture, DateStyle, out periodStart))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la data di inizio competenza (Formato dd-MM-yyyy)", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    DateTime? periodEnd;
                    if (!DateTimeParseHelper.TryParseExact(lineData[Column_EndActivation], DateFormat, Constants.ItalianCulture, DateStyle, out periodEnd))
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
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Descrizione vuota", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    decimal unitPrice = 0;
                    if (lineData[Column_UnitPrice].Trim().Length > 0)
                    {
                        if (!decimal.TryParse(lineData[Column_UnitPrice].Substring(1, lineData[Column_UnitPrice].Length - 1), NumberStyle, Constants.ItalianCulture, out unitPrice))
                        {
                            result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere l'importo", numberRowHeader + i + 1));
                            hasError = true;
                        }
                    }
                    else
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere l'importo", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (hasError)
                        continue;

                    runningTotal += 1 * unitPrice;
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
                    parsedData.Normalized.PeriodStart = DateTime.ParseExact(lineData[Column_StartActivation], DateFormat, Constants.ItalianCulture, DateStyle);
                    parsedData.Normalized.PeriodEnd = DateTimeParseHelper.ParseExact(lineData[Column_EndActivation], DateFormat, Constants.ItalianCulture, DateStyle);
                    parsedData.Normalized.Description = lineData[Column_Subject];
                    parsedData.Normalized.Quantity = 1;
                    parsedData.Normalized.UnitPrice = decimal.Parse(lineData[Column_UnitPrice].Substring(1, lineData[Column_UnitPrice].Length - 1), NumberStyle, Constants.ItalianCulture);

                    // Calcolo valori
                    parsedData.Normalized.TotalPrice = parsedData.Normalized.Quantity * parsedData.Normalized.UnitPrice;
                }
            }

            result.IsSuccess = true;
            return result;
        }
    }
}
