using Aruba.Workflow.Cloud.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;

namespace Aruba.Workflow.Cloud.WFUtils
{
    public class TechnorailCustomerProvider : BaseCustomerProvider
    {
        private bool _isReseller;

        public TechnorailCustomerProvider(UserContext userContext) : base(userContext)
        {
            _isReseller = false;
        }

        public override CustomerInfo GetCustomer(GetCustomerRequest request)
        {
            TECHNO_CLOUD_ReadModelInterface technoCloudReadModelInterface = new TECHNO_CLOUD_ReadModelInterface(this.userContext);
            CUST_ReadModelInterface custReadModelInterface = new CUST_ReadModelInterface(this.userContext);

            var ccService = technoCloudReadModelInterface.GetCloudComputingByUserID(request.UserID);
            if (ccService == null)
            {
                ccService = technoCloudReadModelInterface.GetCloudComputingResellerByCompanyId(request.CompanyID);
                _isReseller = true;
            }                
            if (ccService == null)
                throw new WorkflowOperationException(MessageCodesCloud.ERR_CLOUD_GETCLOUDINFO_TECHNORAIL_CC_NULL.AddPar(request.UserID, request.CompanyID));

            var cloudOwner = technoCloudReadModelInterface.GetCloudOwner(ccService.IDCloudComputing);
            var customerInfo = custReadModelInterface.GetCustomer(null, cloudOwner.IDAnagrafica.ToString());

            return customerInfo;
        }

        public override bool IsReseller()
        {
            return _isReseller;
        }
    }
}
