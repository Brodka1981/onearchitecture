using DTO = Aruba.Business.DTO;

namespace Aruba.Workflow.Office365.Order
{
    public class OPPrepareOrder : OperationBase<DTO.Office365OrderInternal, DTO.Office365Order, NullWorkflowOperationValidator<DTO.Office365OrderInternal>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPPrepareOrder(DTO.Office365OrderInternal parameter) : base(parameter) { }

        public override void Run()
        {
            var isRenew = Parameter.Order.IdToRenew.HasValue;
            var orderHelpers = new OrderHelpers(UserContext);           
           
            //Convert into OrderInternal and validate it
            var office365OrderInternal = Parameter;                

            //Set IsRenewal flag
            office365OrderInternal.Order.IsRenewal = isRenew;                

            //Make mapping of products , prices and provisioning parameters
            var office365Order = orderHelpers.GetOffice365Mapping(office365OrderInternal, isRenew);

            //If is Renew add additional elements if necessary
            if (isRenew)
            {
                office365Order = orderHelpers.AddAdjustmentRenewOrder(Parameter.Order.IdToRenew.Value, office365Order);
                office365Order.Office365Id = Parameter.Order.IdToRenew;
            }

            //Set prices
            orderHelpers.SetPricesOrder(office365Order);

            //Set the result
            Result = office365Order;           
        }        

        public override void Reverse()
        {

        }
    }
}
