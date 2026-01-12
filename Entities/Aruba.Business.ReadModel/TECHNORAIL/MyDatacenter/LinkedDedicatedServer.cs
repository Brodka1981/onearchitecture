using System;

namespace Aruba.Business.ReadModel
{
    public class LinkedDedicatedServer{
        public int Id { get; set; }
        public string ServerName { get; set; }
        public string ServerCustomName { get; set; }
        public string ServerType { get; set; }
        public bool IsActiveLink { get; set; }
        public DateTime? ExpireDate { get; set; }
    }
}
