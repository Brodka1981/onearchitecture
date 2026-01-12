using Aruba.Business.ReadModel.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class Office365RefreshToken
    {
	    public int ID { get; set; }
        public string Value { get; set; }
        public DateTime CreatedOnUtc { get; set; }
    }
}
