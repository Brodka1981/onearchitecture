using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class CloudDiscount
    {        
        public int CustomerId { get; set; }
        public decimal MinThreshold { get; set; }
        public decimal PercentValue { get; set; }
        public DateTime InsertDate { get; set; }
        public DateTime? RevocationDate { get; set; }
        public string Operator { get; set; }  	      
    }
}
