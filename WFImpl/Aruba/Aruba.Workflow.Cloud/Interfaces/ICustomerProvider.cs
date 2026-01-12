using Aruba.Business.ReadModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba.Workflow.Cloud.WFUtils;

namespace Aruba.Workflow.Cloud.Interfaces
{
    interface ICustomerProvider
    {
        CustomerInfo GetCustomer(GetCustomerRequest request);
        bool IsReseller();
    }
}
