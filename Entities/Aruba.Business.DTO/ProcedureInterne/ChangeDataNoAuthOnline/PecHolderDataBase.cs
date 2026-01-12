namespace Aruba.Business.DTO
{

    public class PecHoldeDetailsBase
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string PEC { get; set; }
        public string NewEmail { get; set; }
    }

    public class PecHolderData : PecHoldeDetailsBase
    {

    }
}