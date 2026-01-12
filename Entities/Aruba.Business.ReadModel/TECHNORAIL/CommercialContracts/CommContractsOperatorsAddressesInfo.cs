namespace Aruba.Business.ReadModel
{
    public class CommContractsOperatorsAddressesInfo
    {
        public int OperatorAddressId { get; set; }
        public bool IsAccounting { get; set; }
        public bool IsCustomerCare { get; set; }
        public bool IsOperator { get; set; }
        public bool IsSeller { get; set; }
        public string Email { get; set; }
    }
}