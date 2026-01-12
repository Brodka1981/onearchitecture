using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using RM = Aruba.Business.ReadModel;
using DTO = Aruba.Business.DTO;
namespace Aruba.WebApi.Cloud.Controllers.Order
{

    public class CloudOrderValidator : ApiControllerValidatorBase<DTO.CloudOrder>
    {
        private const int SALES_AREA_ID_FLEXIBLE = 39;
        private const int SALES_AREA_ID_NO_FLEXIBLE = 40;

        private readonly CUST_ReadModelInterface _custReadModel;

        public CloudOrderValidator(ApiControllerBase controller)
            : base(controller)
        {
            _custReadModel = new CUST_ReadModelInterface(Controller.UserContext);
        }

        public override void Validate(DTO.CloudOrder body)
        {
            var rcommModelInterface = new COMM_ReadModelInterface(Controller.UserContext);
            var loginID = rcommModelInterface.GetIDLoginByLogin(body.Login);
            var readModelInterface = new TECHNO_CLOUD_ReadModelInterface(Controller.UserContext);            
            var customerData = _custReadModel.GetCustomer(body.Login, Controller.UserContext.IDAnagraficaTechnorail.ToString());

            //Check for registered customer that has some registration data in blacklist
            var checkMailResult = _custReadModel.GetBlacklistCheckItem(customerData.ContactData.Email, (int)DTO.Blacklist.BlacklistItemTypes.EMail);                        

            if (!checkMailResult.Allowed)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_CUSTOMER_EMAIL_BLACKLISTED.AddPar(body.CustomerID, customerData.ContactData.Email));
            }

            string domain = customerData.ContactData.Email.Split('@')[1];
        
            var checkDomainResult = _custReadModel.GetBlacklistCheckItem(domain, (int)DTO.Blacklist.BlacklistItemTypes.Domain);

            if (!checkDomainResult.Allowed)
            {
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_CUSTOMER_DOMAIN_BLACKLISTED.AddPar(body.CustomerID, domain));
            }

            CheckBlackListPhoneNumber(customerData.ContactData.PhoneNumber, MessageCodesCloud.ERR_CLOUD_ORDER_CUSTOMER_PHONE_BLACKLISTED);
            CheckBlackListPhoneNumber(customerData.ContactData.MobilePhoneNumber, MessageCodesCloud.ERR_CLOUD_ORDER_CUSTOMER_MOBILE_BLACKLISTED);
            CheckBlackListPhoneNumber(customerData.ContactData.FaxNumber, MessageCodesCloud.ERR_CLOUD_ORDER_CUSTOMER_FAX_BLACKLISTED);

            //Check if login is in blocking state
            //CloudComputing
            var isCloudComputingInBlockingState = readModelInterface.GetCloudComputingBlockingState(loginID);

            if (isCloudComputingInBlockingState.HasValue)
            {
                if (isCloudComputingInBlockingState == Business.ReadModel.Enums.CloudServiceState.WaitingForPayment)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE_PAYMENT.AddPar(loginID));
                }
                else
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE.AddPar(loginID));
                }
            }

            //Check if user is blocked
            var cloudUserDetail = readModelInterface.GetCloudDetailsEntity(body.Login);
            if (cloudUserDetail != null && cloudUserDetail.UserStatus != RM.Enums.CloudUserStatus.Active)
            {
                throw new WorkflowOperationException(MessageCodesCloud.VLD_CLOUD_CLOUDCOMPUTING_BLOCKED_USER.AddPar(body.Login));
            }
            
            //Recharge CloudComputing
            //var IsCloudComputingRechargeInBlockingState = readModelInterface.GetCloudComputingRechargeBlockingState(loginID);

            //if (IsCloudComputingRechargeInBlockingState.HasValue)
            //{
            //    if (IsCloudComputingRechargeInBlockingState == Business.ReadModel.Enums.CloudRechargeState.WaitForPayment)
            //    {
            //        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE_PAYMENT.AddPar(loginID));
            //    }
            //    else 
            //    {
            //        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_CLOUDCOMPUTING_IN_BLOCKING_STATE.AddPar(loginID));
            //    }
            //}
            
            //Check if is firstOrder
            var cloudComputingDetail = readModelInterface.GetActiveCloudComputing(loginID);
            var isCloudFirstOrder = cloudComputingDetail == null;
            //Check coupon
            RM.CloudCoupon coupon = null;
            if (!string.IsNullOrWhiteSpace(body.VoucherCode))
            {
                coupon = readModelInterface.GetCloudCoupon(body.VoucherCode);
                if (coupon != null)
                {
                    if ((coupon.Available == 0))
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_NOT_AVAILABLE.AddPar(body.VoucherCode));
                    }

                    if (isCloudFirstOrder && coupon.ValidForRenewing)
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_NOT_VALID_FOR_FIRST_PURCHASE.AddPar(body.VoucherCode));
                    }

                    if (!isCloudFirstOrder && !coupon.ValidForRenewing)
                    {
                        throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_COUPON_NOT_VALID_FOR_RENEWING.AddPar(body.VoucherCode));
                    }
                }
            }

            //Check FiendCode            
            if (!string.IsNullOrEmpty(body.FriendCode) && isCloudFirstOrder)
            {
                var friendCode = readModelInterface.GetCloudFriendCodeValidity(body.FriendCode);

                //If not found frindCode allow saveOrder
                if (friendCode != null && friendCode.IsFriendCodeValid == false)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_INVALID_FRIENDCODE.AddPar(body.FriendCode));
                }
            }

            //Check SalesArea
            if (body.IdAreaVendita.HasValue)
            {
                if (body.IdAreaVendita != SALES_AREA_ID_FLEXIBLE && body.IdAreaVendita != SALES_AREA_ID_NO_FLEXIBLE)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_INVALID_SALESAREAID.AddPar(body.IdAreaVendita));
                }
            }
        }

       
        private void CheckBlackListPhoneNumber(RM.PhoneNumber phoneNumber, MessageCode errorMessageCode)
        {
            if(phoneNumber != null)
            {
                string formattedPhoneNumber = string.Format("{0} {1}", phoneNumber.Prefix, phoneNumber.Number);
                var checkResult = _custReadModel.GetBlacklistCheckItem(formattedPhoneNumber, (int)DTO.Blacklist.BlacklistItemTypes.PhoneNumber);

                if (!checkResult.Allowed)
                {
                    throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_ORDER_CUSTOMER_MOBILE_BLACKLISTED.AddPar(Controller.UserContext.SubjectCode, formattedPhoneNumber));
                }
            }            
        }

    }
}