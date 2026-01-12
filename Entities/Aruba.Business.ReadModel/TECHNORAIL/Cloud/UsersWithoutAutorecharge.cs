using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel
{
    public class UsersWithoutAutorecharge
    {
        public int IDLogin { get; set; }
        public int? UserID { get; set; }
        public int? IDServizioAddebitoAutomatico { get; set; }
        public DateTime? LastEnabledOrDisabledDate { get; set; }
    }
}
