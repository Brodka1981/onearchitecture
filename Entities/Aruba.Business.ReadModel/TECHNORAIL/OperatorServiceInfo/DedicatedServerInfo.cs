using System;
using System.Collections.Generic;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class DedicatedServerInfo
    {
        public int ServerId { get; set; }
        public int ServerArticleId { get; set; }
        public string ServerType { get; set; }
        public bool IsActive { get; set; }
        public bool IsOffline { get; set; }
        public bool? IsSpianato { get; set; }
        public bool? IsAcquistato { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string ServerUserName { get; set; }
        public string ServerStatusOptin { get; set; }
        public string HardwareDescription { get; set; }
        public string BandwidthDescription { get; set; }
        public string OperatingSystemDescription { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerCognomeRs { get; set; }
        public bool IsCustomerCompany { get; set; }
        public string CustomerFiscalCodeOrVatNumber { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerCity { get; set; }
        public string CustomerPostalCode { get; set; }
        public string CustomerProvince { get; set; }
        public string CustomerTelephoneNumber { get; set; }
        public string CustomerEmailAddress { get; set; }
        public string CustomerFaxNumber { get; set; }
        public string CustomerLogin { get; set; }
        public string IpClass { get; set; }
        public string IpDescription { get; set; }
        public string ServerPassword { get; set; }
        public DateTime? ServerOfflineDate { get; set; }
        public DateTime? ServerDeletedDate { get; set; }
        public string ServerPosition { get; set; }
        public int? SwitchPosition { get; set; }
        public int? Rack { get; set; }
        public int? PositionInRack { get; set; }
        public string Room { get; set; }
        public int? IslandID { get; set; }
        public int? IslandCode { get; set; }
        public string IslandDescription { get; set; }
        public int? ServerPositionID { get; set; }
        public string RowServePosition { get; set; }
        public int? ServerFarmID { get; set; }
        public int? ServerFarmCode { get; set; }
        public string ServerFarmName { get; set; }
        public List<DedicatedServerIpAddressInfo> IpAddresses { get; set; }
        public List<DedicatedServerNotes> DedicatedServerNotes { get; set; }

        public List<DedicatedServerItems> ItemsServer { get; set; }
        public List<DedicatedServerItems> NewItemsServer { get; set; }
    }
}