using System.Collections.Generic;
namespace Aruba.Business.DTO.ProcedureInterne.ChangeDataNoAuthOnline.TransactionsOperation
{
    public class CreateTransactionReq
    {
        public List<Constraint> constraints { get; set; }
        public string file { get; set; }
        public List<IdentificationMethod> identificationMethodList { get; set; }
        public string dataStorageMandatory { get; set; }
        public string identificationSubjectType { get; set; }
        public IdentificationSubjectInfo identificationSubjectInfo { get; set; }
        public string callbackUrl { get; set; }
        public string responseType { get; set; }
        public string saleChannel { get; set; }
    }
    public class Constraint
    {
        public string constraintType { get; set; } = "DIGITAL CERTIFICATE";
        public string constraintName { get; set; } = "SerialNumber";
        public string constraintValue { get; set; }
    }

    public class IdentificationMethod
    {
        public string transactionType { get; set; }
        public int transactionTypeVisualizationOrder { get; set; }
    }

    public class SubjectAccount
    {
        public string accountName { get; set; }
        public bool active2Fa { get; set; } = true;
    }

    public class IdentificationSubjectInfo
    {
        public string name { get; set; }
        public string surname { get; set; }
        public string companyName { get; set; } = string.Empty;
        public string companyTin { get; set; } = string.Empty;
        public string tin { get; set; } = string.Empty;
        public string vatNumber { get; set; }
        public string redirectTransactionUrl { get; set; } = "https://webmail.pec.it";
        public List<SubjectAccount> subjectAccounts { get; set; }
    }




}
