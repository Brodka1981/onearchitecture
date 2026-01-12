using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CervedSearchRequest
    {
        [Required]
        public string Query { get; set; }
        public string EntityType { get; set; }
        public bool? HideDeleted { get; set; }
        public bool? IgnoreDeleted { get; set; }
        public DateTime? LimitDate { get; set; }
    }
}
