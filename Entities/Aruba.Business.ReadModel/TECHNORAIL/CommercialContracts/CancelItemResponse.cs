using System;

namespace Aruba.Business.ReadModel
{
    public class CancelItemResponse
    {
        public bool PendingCancellation { get; set; }

        public bool ServiceIsNotActive { get; set; }
    }
}
