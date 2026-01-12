using Newtonsoft.Json;
using System;

namespace Aruba.Workflow.WebApi.ArubaCoreSso
{
    public class UserMigrationResult
    {
        public string LogType { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
        public string TypeAction { get; set; }
        public string LoginAruba { get; set; }
        public int IdAnagrafica { get; set; }
        public string IdentityId { get; set; }
        public string IdJob { get; set; }

        public static UserMigrationResult Parse(string rawData)
        {
            if (string.IsNullOrWhiteSpace(rawData)) return null;

            try
            {
                return JsonConvert.DeserializeObject<UserMigrationResult>(rawData);
            }
            catch
            {
                return null;
            }
        }

        public bool IsMigrationSuccess() => string.Equals(Status, "DONE", StringComparison.InvariantCultureIgnoreCase) && string.Equals(LogType, "SUCCESS", StringComparison.InvariantCultureIgnoreCase);
    }
}