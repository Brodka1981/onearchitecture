using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class CustomerNormalizedPhoneNumbersResponse
    {
        public List<Entry> Entries { get; set; }

        public class Entry
        {
            public string EntryId { get; set; }
            public string Prefix { get; set; }
            public string Number { get; set; }
        }
    }
}