using Aruba.Business.ReadModel.CONNECTIVITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;

namespace Aruba.Interfaces.Connectivity.MessageNet.CallHistory
{
    public class CallHistoryParser
    {
        private readonly char separator = ',';
        private readonly bool removeApex = true;
        private readonly IList<string[]> rowsSplitted;
        private IList<string> headers;

        public CallHistoryParser(IList<string> csvRows, char separator = ';', bool removeApex = true)
        {
            this.separator = separator;
            this.rowsSplitted = new List<string[]>();
            this.removeApex = removeApex;
            this.Parse(csvRows);
        }

        private void Parse(IList<string> allCsvRows)
        {
            foreach (string row in allCsvRows)
            {
                string temporaryRow = row;

                if (this.removeApex)
                    temporaryRow = row.Replace("\"", string.Empty);

                string[] rowValues = temporaryRow.Split(this.separator);

                if (!rowValues.Any())
                    continue;

                if (headers == null)
                {
                    headers = rowValues.ToList();
                }
                else if (rowValues.Length == headers.Count)
                {
                    rowsSplitted.Add(rowValues);
                }
            }

            //TODO: da rivedere
            if (!headers.Any())
            {
                throw new ArgumentException("Headers is empty.");
            }
        }

        public List<CallHistoryRow> BuildRows()
        {
            var rows = new List<CallHistoryRow>();

            if (rowsSplitted.Any())
            {
                for (int row = 0; row < rowsSplitted.Count; row++)
                {
                    var rowObject = new CallHistoryRow();

                    for (int header = 0; header < this.headers.Count; header++)
                    {
                        string key = headers[header];
                        string value = rowsSplitted[row][header];

                        FillRowField(rowObject, key, value);
                    }

                    rows.Add(rowObject);
                }
            }

            return rows;
        }

        public CallHistoryParsedResult BuildPagedRows(CallHistoryFilters filters)
        {
            var toFilter = BuildRows();

            return new CallHistoryParsedResult
            {
                TotalItems = toFilter.Count,
                PageSize = filters.PageSize,
                PageNumber = filters.PageNumber,
                PagesCount = (int)Math.Ceiling((double)toFilter.Count / filters.PageSize),
                RowsFiltered = ApplyFilters(toFilter, filters)
            };

        }

        private static void FillRowField(CallHistoryRow row, string fieldName, string value)
        {
            // "uniqueid";"src";"calldate";"dst";"billsec";"accountcode";"costo";"nome_destinazione"

            switch (fieldName.ToLower())
            {
                case "dst": row.DestinationNumberMasked = value; return;
                case "calldate": row.Timestamp = DateTimeOffset.Parse(value); return;
                case "billsec": row.Duration = TimeSpan.FromSeconds(Math.Ceiling(double.Parse(value, CultureInfo.InvariantCulture))); return; // current_voip_report returns duration (in seconds) as a number with fractional part (167.287) while download_voip_report returns it rounded up (always up) to full seconds (168), so let's normalize it and always return full seconds
                case "costo": row.Cost = decimal.Parse(value, CultureInfo.GetCultureInfo("it-IT")); return;
            }
        }

        private IList<CallHistoryRow> ApplyFilters(IList<CallHistoryRow> toFilter, CallHistoryFilters filters)
        {
            if (filters == null)
            {
                return toFilter;
            }

            var rowsToFilter = toFilter.AsQueryable();

            var sortKeySelector = GetSortKey(filters.SortBy);
            rowsToFilter = SortHelper(rowsToFilter, sortKeySelector, filters.SortAscending);

            rowsToFilter = rowsToFilter.Skip(filters.PageNumber * filters.PageSize)
                                       .Take(filters.PageSize);

            return rowsToFilter.ToList();
        }

        private static Expression<Func<CallHistoryRow, object>> GetSortKey(string sortBy)
        {
            switch (sortBy?.ToLower())
            {
                case "maskedNumber": return x => x.DestinationNumberMasked;
                case "duration": return x => x.Duration;
                case "cost": return x => x.Cost;
                case "timestamp":
                default: return x => x.Timestamp;
            }
        }

        private static IQueryable<TSource> SortHelper<TSource, TKey>(IQueryable<TSource> source, Expression<Func<TSource, TKey>> keySelector, bool sortAscending)
        {
            if (sortAscending)
            {
                return source.OrderBy(keySelector);
            }
            else
            {
                return source.OrderByDescending(keySelector);
            }
        }

        public T GetSafeValue<T>(IDictionary<string, object> row, string key)
        {
            T toReturn = default(T);
            if (row == null)
            {
                return toReturn;
            }

            if (!row.ContainsKey(key))
            {
                return toReturn;
            }

            try
            {
                return (T)Convert.ChangeType(row[key], typeof(T));
            }
            catch (InvalidCastException)
            {
                throw new ArgumentException($"Cast not accepted for {row[key]}");
            }
        }
    }
}
