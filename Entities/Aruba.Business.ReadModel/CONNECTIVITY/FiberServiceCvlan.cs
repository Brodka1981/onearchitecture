namespace Aruba.Business.ReadModel
{
    public class FiberServiceCvlan
    {
        public string Pop { get; set; }
        public string Kit { get; set; }
        public int Svlan { get; set; }
        public int Cvlan { get; set; }
        public int CvlanAvailable { get; set; }
        public int CvlanTotal { get; set; }
        public int CvlanPercantageUsage { get; set; }
    }
}