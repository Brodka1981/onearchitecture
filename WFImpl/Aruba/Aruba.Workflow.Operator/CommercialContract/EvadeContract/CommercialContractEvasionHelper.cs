using System;
using System.Collections.Generic;
using System.Linq;
using Aruba.Business.DTO;

namespace Aruba.Workflow.Operator.CommercialContract
{
    public class EvasionHelper
    {
        public List<CommercialContractServiceItemAssignedResource> PrepareAssignedResourceGroups(List<CommercialContractServiceItemAssignedResource> assignedResources)
        {
            var groupedResources = new List<CommercialContractServiceItemAssignedResource>();

            foreach (CommercialContractServiceItemAssignedResource resource in assignedResources)
            {
                CommercialContractServiceItemAssignedResource groupedResource = groupedResources.SingleOrDefault(res => res.ArticleId == resource.ArticleId && res.ResourceCode == resource.ResourceCode);
                if (groupedResource == null)
                {
                    groupedResources.Add(new CommercialContractServiceItemAssignedResource
                    {
                        ArticleId = resource.ArticleId,
                        Quantity = 0,
                        ResourceAssignDate = null,
                        ResourceCode = resource.ResourceCode,
                        ResourceIsCustomProduct = resource.ResourceIsCustomProduct,
                        ServiceItemId = resource.ServiceItemId
                    });
                }
            }

            return groupedResources;
        }

        public void GroupAssignedResources(CommercialContractServiceItemAssignedResource groupedResource, List<CommercialContractServiceItemAssignedResource> assignedResources)
        {
            foreach (CommercialContractServiceItemAssignedResource resource in assignedResources)
            {
                groupedResource.Quantity = groupedResource.Quantity + resource.Quantity;

                DateTime? assignDate = resource.ResourceAssignDate.HasValue ? (DateTime?)resource.ResourceAssignDate.Value.Date : null;
                if (assignDate.HasValue && (!groupedResource.ResourceAssignDate.HasValue || groupedResource.ResourceAssignDate.Value > assignDate))
                {
                    groupedResource.ResourceAssignDate = assignDate;
                }
            }
        }
    }
}