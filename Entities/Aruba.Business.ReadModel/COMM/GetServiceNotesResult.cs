using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class GetServiceNotesResult
    {
        public GetServiceNotesResult()
        {
            Items = new List<ServiceNoteResult>();
        }
        public int Count { get; set; }
        public List<ServiceNoteResult> Items { get; set; }
    }

    public class ServiceNoteResult
    {
        public int RowNum { get; set; }
        public Nullable<int> ServiceNoteID { get; set; }
        public Nullable<int> ServiceID { get; set; }
        public string Text { get; set; }
        public Nullable<System.DateTime> CreatedOnUtc { get; set; }
        public string Operator { get; set; }
        public int Priority { get; set; }
    }

}
