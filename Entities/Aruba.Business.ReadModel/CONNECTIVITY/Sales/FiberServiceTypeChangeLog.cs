using Aruba.Business.ReadModel.Enums;
using System;

namespace Aruba.Business.ReadModel
{
    public class FiberServiceTypeChangeLog
    {
        public FiberServiceType SourceServiceType { get; set; }
        public FiberServiceType DestinationServiceType { get; set; }
        public DateTime ChangedOnUtc { get; set; }
    }
}