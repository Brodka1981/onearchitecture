using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo
{
    public class OperatorAreaMyDatacenterServiceToEnable
    {
        public string MultiOrderID { get; set; }
        public int OrderID { get; set; }
        public DateTime? OrderDate { get; set; }
        public int ServiceID { get; set; }
        public byte? ServiceTypeID { get; set; }
        public string ServiceType { get; set; }
        public string ServiceDescription { get; set; }
        public bool? Enabled { get; set; }
        public bool? Cleared { get; set; }
        public bool? Purchased { get; set; }
        public string ServiceName { get; set; }
        public int? ServerBandwidth { get; set; }
        public int? ServerOperatingSystem { get; set; }
        public string ServerOSInstallHDD { get; set; }
        public bool? TopCustomer { get; set; }
        public bool? NotRenewing { get; set; }
        public int AnagraphicID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerLastNameOrBusinessName { get; set; }
        public string VatOrTaxID { get; set; }
        public string CustomerLogin { get; set; }
        public string FirewallMode { get; set; }
        public string ServiceTableName { get; set; }

        public List<OperatorAreaMyDatacenterItem> Items { get; set; }
        public List<OperatorAreaMyDatacenterServiceNote> Notes { get; set; }
        public List<OperatorAreaMyDatacenterRaidConfiguration> RaidConfigurations { get; set; }

        public OperatorAreaMyDatacenterServiceToEnable() 
        {
            Items = new List<OperatorAreaMyDatacenterItem>();
            Notes = new List<OperatorAreaMyDatacenterServiceNote>();
            RaidConfigurations = new List<OperatorAreaMyDatacenterRaidConfiguration>();
        }

        public OperatorAreaMyDatacenterServiceToEnable(List<Technorail.DAL.USP_OperatorArea_GetServicesToEnable_Result> dbServiceRecords) : base() 
        {
            var serviceInfo = dbServiceRecords.FirstOrDefault();
            if (serviceInfo != null)
            {
                ServiceDescription = dbServiceRecords.Where(x => x.IsMainItem == true).FirstOrDefault()?.ItemArticleDescription;
                MultiOrderID = string.IsNullOrEmpty(serviceInfo.MultiOrderID) ? string.Empty : serviceInfo.MultiOrderID.Trim();
                OrderID = serviceInfo.OrderID;
                OrderDate = serviceInfo.OrderDate;
                ServiceID = serviceInfo.ServiceID;
                ServiceTypeID = serviceInfo.ServiceTypeID;
                ServiceType = serviceInfo.ServiceType;
                Enabled = serviceInfo.Enabled;
                Cleared = serviceInfo.Cleared;
                Purchased = serviceInfo.Purchased;
                ServiceName = serviceInfo.ServiceName;
                ServerOSInstallHDD = serviceInfo.ServerOSInstallHDD;
                FirewallMode = serviceInfo.FirewallMode;
                TopCustomer = serviceInfo.TopCustomer;
                NotRenewing = serviceInfo.NotRenewing;
                AnagraphicID = serviceInfo.AnagraphicID;
                CustomerName = serviceInfo.CustomerName;
                CustomerLastNameOrBusinessName = serviceInfo.CustomerLastNameOrBusinessName;
                VatOrTaxID = serviceInfo.VatOrTaxID;
                CustomerLogin = serviceInfo.CustomerLogin;
                ServiceTableName = serviceInfo.ServiceTableName;

                Items = dbServiceRecords.Select(x => new OperatorAreaMyDatacenterItem(x))
                    .GroupBy(x => x.ItemID)
                    .Select(x => x.First())
                    .OrderBy(x => x.ItemID)
                    .ToList();

                Notes = dbServiceRecords.Where(x => x.NoteDetailID.HasValue).Select(x => new OperatorAreaMyDatacenterServiceNote(x))
                    .GroupBy(x => x.NoteID)
                    .Select(x => x.First())
                    .OrderBy(x => x.NoteID)
                    .ToList();

                RaidConfigurations = dbServiceRecords.Where(x => x.ServerRaidConfigurationID.HasValue).Select(x => new OperatorAreaMyDatacenterRaidConfiguration(x))
                    .GroupBy(x => x.RaidConfigurationID)
                    .Select(x => x.First())
                    .OrderBy(x => x.RaidConfigurationID)
                    .ToList();
            }

        }
    }
}
