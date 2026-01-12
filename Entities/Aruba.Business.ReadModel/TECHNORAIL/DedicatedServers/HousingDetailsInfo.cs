using System;
using System.Collections.Generic;
using Aruba.Business.ReadModel.Enums;

namespace Aruba.Business.ReadModel
{
    public class HousingDetailsInfo : ServerBaseInfo
    {
        public List<ReadModel.ServerDetailsInfoElement> Attributes { get; set; }
        public string BandwidthCode { get; set; }
        public string BandwidthDescription { get; set; }
        public string PowerCode { get; set; }
        public string PowerDescription { get; set; }
        public bool IsAutomaticallyRenewed { get; set; }
        public bool Renewable { get; set; }
        public BandwidthItem BandwidthFlat { get; set; }
        public BandwidthConsumption BandwidthConsumption { get; set; }
        public string SwitchIp { get; set; }
        public int? SwitchPort { get; set; }
        public bool HasUnevadedItems { get; set; }
    }
}