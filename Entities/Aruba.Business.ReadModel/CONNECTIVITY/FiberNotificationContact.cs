using System;

namespace Aruba.Business.ReadModel
{
    public class FiberNotificationContact
    {
        public int ContactId { get; set; }
        public string ExtraData { get; set; }
        public string Email { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsNotificationSent { get; set; }
    }
}