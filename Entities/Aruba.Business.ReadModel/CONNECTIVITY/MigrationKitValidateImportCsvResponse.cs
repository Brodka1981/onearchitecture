namespace Aruba.Business.ReadModel
{
    public class MigrationKitValidateImportCsvResponse
    {
        public int TotalLines { get; set; }
        public bool IsValid { get; set; }
        public string ErrorDescription { get; set; }
    }
}
