namespace Aruba.Business.ReadModel
{
    public class Office365LicenseDetailsInfo : Office365LicenseInfo
    {
        public decimal? Cost { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? FutureCost { get; set; }
        public int Duration { get; set; }
        public int? UserId { get; set; }
	}
}