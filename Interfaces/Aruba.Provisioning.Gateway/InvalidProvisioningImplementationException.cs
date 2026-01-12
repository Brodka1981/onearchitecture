using System;

namespace Aruba.Provisioning.Gateway
{
    class InvalidProvisioningImplementationException : ApplicationException
    {
        internal InvalidProvisioningImplementationException(int serviceTypeID, Type inputType, Type resultType, int companyID, int? brandID)
            : base(String.Format("Invalid implementation resolved by ProvisioningImplementationFactory for serviceTypeID: {0}, inputType: {1}, resultType: {2}, companyID: {3}, brandID: {4}. Check factory implementation.",
                serviceTypeID, inputType, resultType, companyID, brandID.HasValue ? brandID.Value.ToString() : "null"))
        { }
    }
}