using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Workflow.ESecurity.ExternalProviders.DocFly3.Entities
{
    class BaseUserArchivesData
    {
        public int? totalElements { get; set; }
        public int? totalPages { get; set; }
        public int? size { get; set; }
        public ArchiveResponse[] content { get; set; }
        public int? number { get; set; }
        public Sort sort { get; set; }
        public bool? first { get; set; }
        public bool? last { get; set; }
        public int? numberOfElements { get; set; }
        public Pageable pageable { get; set; }
        public bool? empty { get; set; }
    }

    public class Sort
    {
        public bool? unsorted { get; set; }
        public bool? sorted { get; set; }
        public bool? empty { get; set; }
    }

    public class Pageable
    {
        public int? offset { get; set; }
        public Sort sort { get; set; }
        public int? pageNumber { get; set; }
        public int? pageSize { get; set; }
        public bool? paged { get; set; }
        public bool? unpaged { get; set; }
    }
}
