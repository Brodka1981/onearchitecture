namespace Aruba.Business.ReadModel
{
    public class SpidBusinessConfiguration
    {
        public string ImportConventionCode { get; }
        public string ImportRenewConventionCode { get; }
        public int RenewDaysLimit { get; }

        public SpidBusinessConfiguration(string conventionImport, string conventionImportRenew, int daysLimit)
        {
            ImportConventionCode = conventionImport;
            ImportRenewConventionCode = conventionImportRenew;
            RenewDaysLimit = daysLimit;
        }
    }

}
