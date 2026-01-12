using System;

namespace Aruba.Business.ReadModel
{
    public class DedicatedServer
    {
        public int OrderId { get; set; }
        public int ID { get; set; }
        public int TypeId { get; set; }
        public string ServerName { get; set; }
        public string Login { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int UserId { get; set; }
    }
}
