using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class IntranetOrderTypesResult
    {
        /// <summary>
        /// Lista contenente le tipologie di ordini
        /// </summary>
        public List<IntranetOrderTypes> OrderTypesList { get; set; }
    }

    public class IntranetOrderTypes
    {
        public int OrderTypeID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
}