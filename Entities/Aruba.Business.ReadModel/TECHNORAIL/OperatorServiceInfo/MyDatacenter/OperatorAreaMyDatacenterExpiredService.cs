using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class OperatorAreaMyDatacenterExpiredService
    {
        public int ServiceID { get; set; }
        public byte? ServiceTypeID { get; set; }
        public string ServiceName { get; set; }
        public string ServiceType { get; set; }
        public string MultiOrderID { get; set; }
        public bool? Enabled { get; set; }
        public bool? Offline { get; set; }
        public bool? Cleared { get; set; }
        public bool? Purchased { get; set; }
        public DateTime? ActivationDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public int? ExpiredDays { get; set; }
        public int? OfflineDays { get; set; }
        public string UserName { get; set; }
        public string ServiceDescription { get; set; }
        public string ServerBandwidth { get; set; }
        public string ServerOperatingSystem { get; set; }
        public string ServerOSInstallHDD { get; set; }
        public string FirewallMode { get; set; }
        public bool? TopCustomer { get; set; }
        public bool? NotRenewing { get; set; }
        public int AnagraphicID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerLastNameOrBusinessName { get; set; }
        public string VatOrTaxID { get; set; }
        public string CustomerLogin { get; set; }
        public string IPClass { get; set; }
        public string IPDescription { get; set; }
        public DateTime? OfflineDate { get; set; }
        public string CabinetPosition { get; set; }
        public int? SwitchPort { get; set; }
        public int? Rack { get; set; }
        public int? RackPosition { get; set; }
        public string Room { get; set; }
        public int? IslandID { get; set; }
        public int? IslandCode { get; set; }
        public string IslandDescription { get; set; }
        public int? ServicePositionID { get; set; }
        public string ServiceRowPosition { get; set; }
        public int? ServiceFarmID { get; set; }
        public int? ServiceFarmCode { get; set; }
        public string ServiceFarmName { get; set; }
        public string ServiceTableName { get; set; }


        public OperatorAreaMyDatacenterExpiredService() 
        {
        }

        public OperatorAreaMyDatacenterExpiredService(Technorail.DAL.USP_OperatorArea_GetExpiredServicesList_Result dbService) : base() 
        {
            ServiceID = dbService.ServiceID;
            ServiceTypeID = dbService.ServiceTypeID;
            ServiceName = dbService.ServiceName;
            ServiceType = dbService.ServiceType;
            MultiOrderID = (string.IsNullOrEmpty(dbService.MultiOrderID)) ? string.Empty : dbService.MultiOrderID.Trim();
            Enabled = dbService.Enabled;
            Offline = dbService.Offline;
            Cleared = dbService.Cleared;
            Purchased = dbService.Purchased;
            ActivationDate = dbService.ActivationDate;
            ExpirationDate = dbService.ExpirationDate;
            ExpiredDays = dbService.ExpiredDays;
            OfflineDays = dbService.OfflineDays;
            UserName = dbService.UserName;
            ServiceDescription = dbService.ServiceDescription;
            ServerBandwidth = dbService.ServerBandwidth;
            ServerOperatingSystem = dbService.ServerOperatingSystem;
            ServerOSInstallHDD = dbService.ServerOSInstallHDD;
            FirewallMode = dbService.FirewallMode;
            TopCustomer = dbService.TopCustomer;
            NotRenewing = dbService.NotRenewing;
            AnagraphicID = dbService.AnagraphicID;
            CustomerName = dbService.CustomerName;
            CustomerLastNameOrBusinessName = dbService.CustomerLastNameOrBusinessName;
            VatOrTaxID = dbService.VatOrTaxID;
            CustomerLogin = dbService.CustomerLogin;
            IPClass = dbService.IPClass;
            IPDescription = dbService.IPDescription;
            OfflineDate = dbService.OfflineDate;
            CabinetPosition = dbService.CabinetPosition;
            SwitchPort = dbService.SwitchPort;
            Rack = dbService.Rack;
            RackPosition = dbService.RackPosition;
            Room = dbService.Room;
            IslandID = dbService.IslandID;
            IslandCode = dbService.IslandCode;
            IslandDescription = dbService.IslandDescription;
            ServicePositionID = dbService.ServicePositionID;
            ServiceRowPosition = dbService.ServiceRowPosition;
            ServiceFarmID = dbService.ServiceFarmID;
            ServiceFarmCode = dbService.ServiceFarmCode;
            ServiceFarmName = dbService.ServiceFarmName;
            ServiceTableName = dbService.ServiceTableName;
        }
    }
}
