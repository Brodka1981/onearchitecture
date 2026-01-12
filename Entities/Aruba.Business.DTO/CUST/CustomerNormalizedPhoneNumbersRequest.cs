using System.Collections.Generic;

namespace Aruba.Business.DTO
{
    public class CustomerNormalizedPhoneNumbersRequest
    {
        public List<Entry> Entries { get; set; }

        public class Entry
        {
            public string EntryId { get; set; }
            public string Number { get; set; }
        }
    }
}