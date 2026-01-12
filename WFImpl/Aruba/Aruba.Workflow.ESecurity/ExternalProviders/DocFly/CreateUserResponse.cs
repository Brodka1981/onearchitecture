using System;
using System.Collections.Generic;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly
{
    public class CreateUserResponse
    {
        public NewUserData data { get; set; }
        public string status { get; set; }
        public IDictionary<string, string> message { get; set; }
        public int? ErrorCode { get; internal set; }
        public string ErrorMessage { get; internal set; }
        public bool Success { get; set; }
    }

    public class NewUserData
    {
        public string ragioneSociale { get; set; }
        public string pec { get; set; }
        public string indirizzo { get; set; }
        public string cap { get; set; }
        public string comune { get; set; }
        public string stato { get; set; }
        public string resellerCode { get; set; }
        public string riferimentoEsterno { get; set; }
        public string codiceFiscale { get; set; }
        public string partitaiva { get; set; }
        public int numUtenti { get; set; }
        public int numArchivi { get; set; }
        public int numClassi { get; set; }
        public int numGb { get; set; }
        public string dataScadenza { get; set; }
        public string username { get; set; }
        public int numUtentiAllocati { get; set; }
        public int numArchiviAllocati { get; set; }
        public int numClassiAllocate { get; set; }
        public long numGbAllocatiInByte { get; set; }
        public string otp { get; set; }
    }

}