using System;
using System.Linq;
using System.Collections.Generic;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Interfaces.Helpers
{
    public class COMM_Helper
    {
        public static string GetOrderElementDescription(List<ReadModel.ProvisioningParameterInternal> descriptiveParameters, List<DTO.OrderElementInternal> allOrderElements, DTO.OrderElementInternal element, string partsSeparator)
        {
            string description = null;
            if (descriptiveParameters == null || allOrderElements == null)
            {
                return null;
            }
            if (partsSeparator == null)
            {
                partsSeparator = String.Empty;
            }

            if (element != null && element.ProvisioningParameters != null && element.ProvisioningParameters.Any())
            {
                var provisioningTypeID = element.ProvisioningParameters[0].ProvisioningTypeID;
                var parameterNames = element.ProvisioningParameters.Select(param => param.ParameterName.ToUpperInvariant());

                var descriptiveParameter = descriptiveParameters.FirstOrDefault(param => param.ProvisioningTypeID == provisioningTypeID && parameterNames.Contains(param.ParameterName.ToUpperInvariant()));
                if (descriptiveParameter != null)
                {
                    description = element.ProvisioningParameters
                        .Single(param => param.ParameterName.ToUpperInvariant() == descriptiveParameter.ParameterName.ToUpperInvariant())
                        .ParameterValue;
                }
            }

            if (description == null)
            {
                var descriptionParts = new List<string>();
                int? parentElementNumber = null;
                if (element != null)
                {
                    parentElementNumber = element.ElementNumber;
                }

                var subElements = allOrderElements.Where(subElement => subElement.ParentElementNumber == parentElementNumber);
                foreach (var subElement in subElements)
                {
                    var subDescription = GetOrderElementDescription(descriptiveParameters, allOrderElements, subElement, partsSeparator);
                    if (subDescription != null)
                    {
                        descriptionParts.Add(subDescription);
                    }
                }
                if (descriptionParts.Count > 0)
                {
                    description = String.Join(partsSeparator, descriptionParts);
                }
            }

            return description;
        }        
    }
}