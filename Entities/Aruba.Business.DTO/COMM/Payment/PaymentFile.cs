using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PaymentFile
    {
        public string CompanyCode { get; set; }
        public string Filename { get; set; }
        public int PaymentFileTypeID { get; set; }
       
        
        public long? Size { 
            get
            {
                if (Contents.Length > 0)
                    return Contents.Length;
                else
                    return 0;
            }
            
        }
       
               
        public byte[] Contents { get; set; }
    }
}
