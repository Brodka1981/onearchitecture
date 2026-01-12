namespace Aruba.Business.ReadModel
{
    public class AllineaSMSTrendooResult
    {
        public AllineaSMSTrendooResult(bool success, bool hasUpdated, string message)
        {
            Success = success;
            HasUpdated = hasUpdated;
            Message = message;
        }

        public bool Success { get; }
        public bool HasUpdated { get; }
        public string Message { get; }
    }


    public static class AllineaSMSTrendooConst
    {
        public const int TrendooName_SurnameFieldlimit = 49;
        public const int TrendooCity_Province_CFFieldlimit = 40;
        public const int TrendooZipCodeFieldlimit = 20;
        public const int TrendooAddress_CompanyNameFieldlimit = 128;
    }
}
