using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice
{
    public class PassiveInvoiceGetFilterDataResponse
    {
        public List<PassiveInvoiceGetFilterDataCurrency> Currencies { get; set; }
        public List<PassiveInvoiceGetFilterDataProvider> Providers { get; set; }
        public List<PassiveInvoiceGetFilterDataEntryType> EntryTypes { get; set; }
        public List<PassiveInvoiceGetFilterDataTemplateType> TemplateTypes { get; set; }
        public List<PassiveInvoiceGetFilterDataExclusions> Exclusions { get; set; }
        public List<PassiveInvoiceGetFilterDataTemporalType> TemporalTypes { get; set; }
        public List<PassiveInvoiceGetFilterDataEntryMode> EntryModes { get; set; }
        public List<PassiveInvoiceGetFilterDataEntryBoundsStyle> EntryBoundsStyles { get; set; }
    }

    public class PassiveInvoiceGetFilterDataEntryBoundsStyle : PassiveInvoiceIdNamePair { }
    public class PassiveInvoiceGetFilterDataEntryMode : PassiveInvoiceIdNamePair { }
    public class PassiveInvoiceGetFilterDataTemporalType : PassiveInvoiceIdNamePair { }

    public class PassiveInvoiceGetFilterDataExclusions : PassiveInvoiceIdNamePair
    {
        public string ShortName { get; set; }
    }

    public class PassiveInvoiceGetFilterDataTemplateType : PassiveInvoiceIdNamePair
    {
        public int ProviderId { get; set; }
    }

    public class PassiveInvoiceGetFilterDataCurrency : PassiveInvoiceIdNamePair { }

    public class PassiveInvoiceGetFilterDataProvider : PassiveInvoiceIdNamePair
    {
        public List<PassiveInvoiceGetFilterDataType> Types { get; set; }
    }

    public class PassiveInvoiceGetFilterDataEntryType : PassiveInvoiceIdNamePair
    {
        public PassiveInvoiceEntryTemporalType TemporalTypeId { get; set; }
        public List<int> ModeIds { get; set; }
        public List<int> BoundsStyleIds { get; set; }
        public List<PassiveInvoiceGetFilterDataEntry> Entries { get; set; }
        public List<PassiveInvoiceGetFilterDataMatchCriteria> MatchCriterias { get; set; }
    }

    public class PassiveInvoiceGetFilterDataType : PassiveInvoiceIdNamePair
    {
        public int ProviderId { get; set; }
    }

    public class PassiveInvoiceGetFilterDataEntry : PassiveInvoiceIdNamePair
    {
        public int ProviderId { get; set; }
    }

    public class PassiveInvoiceGetFilterDataMatchCriteria : PassiveInvoiceIdNamePair
    {
        public int ProviderId { get; set; }
    }
}
