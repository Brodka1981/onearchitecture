using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CommercialContractEditorLookup
    {
        public Dictionary<int, List<int>> MasterServiceArticleRules { get; set; }

        public Dictionary<int, List<int>> DiscountArticleRules { get; set; }

        public List<CommercialContractBillingType> BillingTypes { get; set; }

        public List<CommercialContractPaymentTerm> PaymentTerms { get; set; }

        public List<CommercialContractCategoryInfo> Categories { get; set; }

        public List<CommercialContractSubcategoryInfo> Subcategories { get; set; }

        public List<CommercialContractServiceArticleValidationRule> ServiceArticleValidationRules { get; set; }

        public List<CommercialContractServiceArticleCompatibilityRule> ServiceArticleCompatibilityRule { get; set; }

        public List<CommercialContractEvasionStatus> ContractEvasionStatuses { get; set; }

        public List<CommercialContractStatus> ContractStatuses { get; set; }

        public List<CommercialContractServiceTypeInfo> ContractServiceTypes { get; set; }

        public List<CommercialContractAccountingCodeInfo> AccountingCodes { get; set; }

        public List<CommContractsOperatorsAddressesInfo> OperatorAddresses { get; set; }

        public List<CommercialContractServiceMetadataDefinition> ContractServiceMetadataDefinitions { get; set; }
        
    }
}