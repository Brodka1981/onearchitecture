using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.COMM
{
    public class ProductFamilyCategory
    {
        public int ProductFamilyCategoryID { get; set; }
        public int ProductFamilyID { get; set; }
        public int ProductCategoryID { get; set; }
        public bool IsSecondary { get; set; }
    }
}
