namespace Aruba.Business.DTO.ExternalServices.Exentrica
{
    public class SpidIdentityRenewabilityData
    {
        public bool IsRenewable { get; set; }
        public RenewType RenewType { get; set; }

        public SpidIdentityRenewabilityData(
            bool isRenewable, 
            int renewTypeId, 
            string renewTypeCode,
            string  renewTypeDescription)
        {
            IsRenewable = isRenewable;
            RenewType = new RenewType(renewTypeId, renewTypeCode, renewTypeDescription);

        }
    }

    public class RenewType
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }

        public RenewType(int id, string code, string description)
        {
            Id = id;
            Code = code;
            Description = description;
        }
    }


}
