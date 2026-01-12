using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations
{
    public class OFOpenStreamCDAssurance : IPassiveInvoiceEtl
    {
        private const string DateFormat = "dd/MM/yyyy";
        private const DateTimeStyles DateStyle = DateTimeStyles.AssumeLocal;
        private const NumberStyles NumberStyle = NumberStyles.Float;

        private const string Column_ResourceId = "ID Risorsa";
        private const string Column_Date = "Data intervento";
        private const string Column_Subject = "Oggetto di fatturazione";
        private const string Column_Activity = "Attività eseguita";
        private const string Column_Reason = "Causale Chiusura";
        private const string Column_Type = "Tipologia intervento";
        private const string Column_IavCode = "Codice IAV";
        private const string Column_IavDescription = "Descrizione IAV";
        private const string Column_IavPin = "PIN IAV";
        private const string Column_UnitPrice = "Contributo una tantum";

        internal readonly List<string> columnNames;
        internal Func<byte[], ITableReader> tableReaderFactory;

        public IReadOnlyList<string> Columns => columnNames.AsReadOnly();

        public OFOpenStreamCDAssurance()
        {
            columnNames = new List<string>
            {
                "Numero TT",
                "Codice Comunicazione OLO",
                Column_Subject,
                Column_ResourceId,
                Column_Date,
                Column_Type,
                Column_Activity,
                Column_Reason,
                Column_IavCode,
                Column_IavDescription,
                Column_IavPin,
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

                    if (string.IsNullOrEmpty(lineData[Column_Subject]))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Oggetto di fatturazione vuoto", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (string.IsNullOrEmpty(lineData[Column_ResourceId]))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("ID Risorsa vuoto", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    DateTime dataIntervento;
                    if (!DateTime.TryParseExact(lineData[Column_Date], DateFormat, Constants.CurrentCulture, DateStyle, out dataIntervento))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Impossibile leggere la Data intervento", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    decimal contribution;
                    if (!decimal.TryParse(lineData[Column_UnitPrice], NumberStyle, Constants.CurrentCulture, out contribution))
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Contributo una tantum formato errato", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (contribution < 0)
                    {
                        result.Errors.Add(ValidateErrorDetail.FromDefaults("Contributo una tantum non ha un valore valido", numberRowHeader + i + 1));
                        hasError = true;
                    }

                    if (hasError)
                        continue;

                    runningTotal += contribution;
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
                    parsedData.Normalized.PeriodStart = DateTime.ParseExact(lineData[Column_Date], DateFormat, Constants.CurrentCulture, DateStyle);
                    parsedData.Normalized.PeriodEnd = null;

                    var descNoIav = $"{lineData[Column_Subject]}|{lineData[Column_Activity]}|{lineData[Column_Reason]}|{lineData[Column_Type]}";
                    var descIav = $"{lineData[Column_Subject]}|{lineData[Column_IavCode]}|{lineData[Column_IavDescription]}|{lineData[Column_IavPin]}";

                    parsedData.Normalized.Description = (string.IsNullOrEmpty(lineData[Column_IavCode])) ? descNoIav : descIav;

                    parsedData.Normalized.Quantity = 1;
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
