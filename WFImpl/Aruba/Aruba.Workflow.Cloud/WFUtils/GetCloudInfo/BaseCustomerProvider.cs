using Aruba.Workflow.Cloud.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Common;

namespace Aruba.Workflow.Cloud.WFUtils
{
    public abstract class BaseCustomerProvider : ICustomerProvider
    {
        protected UserContext userContext;

        public BaseCustomerProvider(UserContext userContext)
        {
            this.userContext = userContext;
        }

        public abstract CustomerInfo GetCustomer(GetCustomerRequest request);
        public abstract bool IsReseller();
    }
}
