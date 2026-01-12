using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Office365.MicrosoftGraph.Models
{
    public class ResultWithException<T>
    {
        public T Result { get; set; }
        public Exception Exception { get; set; } = null;
    }
}
