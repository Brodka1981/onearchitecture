namespace Aruba.Business.ReadModel
{
    public class FiberServiceKitProvisioning
    {
        public string Kit { get; set; }
        public string ProvinceCode { get; set; }
        public bool ToOrder { get; set; }
        public bool ToImport { get; set; }
    }
}