using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.DTO
{
    public class PostFormContactRequest
    {
        public FormContact FormContact { get; set; }
        public GdprParameters GdprParameters { get; set; }
    }
}
