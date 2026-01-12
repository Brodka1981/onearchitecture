using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel
{
    public class AdministrationUser
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Role { get; set; }

        public string ServiceName { get; set; }
    }
}
