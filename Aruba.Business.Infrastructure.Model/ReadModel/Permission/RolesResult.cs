using System.Collections.Generic;

namespace Aruba.Business.Infrastructure.Model.ReadModel.Permission
{
    public class RolesResult
    {
        public List<Role> Items { get; set; }
        public int PageNum { get; set; }
        public int TotalItems { get; set; }
    }
}
