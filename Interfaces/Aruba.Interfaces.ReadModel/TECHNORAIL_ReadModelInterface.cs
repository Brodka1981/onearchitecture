using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using Aruba.Business.ReadModel;
using Aruba.Technorail.DAL;

namespace Aruba.Interfaces.ReadModel
{
    public class TECHNORAIL_ReadModelInterface
    {
        ArubaTechnorailDAL dal;

        public TECHNORAIL_ReadModelInterface(string connectionString, string providerName)
        {
            dal = new ArubaTechnorailDAL(connectionString, providerName);
        }

        public int? GetLoginFromAnagrafica(string contextUserName)
        {

            var result = dal.ArubaTechnorailContext.USP_GetLoginFromAnagrafica(contextUserName).ToList();
            if (result != null && result.Any())
            {
                return result.FirstOrDefault().Value;
            }
            else
            {
                return null;
            }
        }

        public ItemDetails GetItemDetails(int orderID)
        {
            var result = dal.ArubaTechnorailContext.USP_GetItemDetails(orderID);
            if (result != null && result.Any())
            {
                return result.Select(r => new ItemDetails()
                {
                    ItemID = r.IDItems,
                    OrderID = r.IDOrdine,
                    ArticleID = r.IDArticolo,
                    ArticleDescription = r.DescrizioneArt,
                    SaleAreaID = r.IDAreaVendita,
                    AnagFatID = r.IDAnagFat,
                    Cost = r.Costo,
                    FutureCost = r.CostoFuturo,
                    Duration = r.Durata,
                    Quantity = r.Quantita,
                    LinkID = r.IDCollegamento,
                    SaleTypeID = r.IDTipoVendita,
                    OrderedPackageID = r.IDPacchettoOrdinato
                }).FirstOrDefault();
            }
            else
            {
                return null;
            }

        }


        public CustomerInfoContactData GetAnagraficaDetails(int anagraficaID)
        {
            var customerData = new CustomerInfoContactData();
            var result = dal.ArubaTechnorailContext.USP_GetAnagraficaDetails(anagraficaID);

            if (result != null && result.Any())
            {
                return result.Select(r => new CustomerInfoContactData()
                {
                    FirstName = r.Nome,
                    LastName = r.CognomeRs,
                    StreetAddress = r.Indirizzo,
                    City = r.Comune,
                    Province = r.Pr
                }).FirstOrDefault();
            }
            else
            {
                return null;
            }

        }

        public int? GetResellerID(string login)
        {
            var result = dal.ArubaTechnorailContext.USP_GetIDRivenditore(login);

            if (result != null && result.Any())
            {
                return result.FirstOrDefault().Value;
            }
            else
            {
                return null;
            }
        }


        public List<DedicatedServer> GetDedicatedServers(int serverType)
        {            
            var objectContext = (dal.ArubaTechnorailContext as IObjectContextAdapter).ObjectContext;
            objectContext.CommandTimeout = 180;
            
            var list = dal.ArubaTechnorailContext.USP_GetDedicatedServers(serverType).Select(ds=> new DedicatedServer
            {
                OrderId = ds.IDOrdine.Value,
                ID = ds.ID.Value,
                TypeId = ds.TypeId.Value,
                ServerName = ds.NomeServer,
                Login = ds.Login,
                ExpirationDate = ds.DataScadenza.Value,
                UserId = ds.UserID.Value
            }).ToList();
            return list;
        }

        public List<DedicatedServerInfo> GetListDedicatedServer(string login)
        {
            var result = dal.ArubaTechnorailContext.USP_DedicatedServers_GetDedicatedServerList(login);

            if (result == null) 
                return null;

            var resultList = result.ToList();

            if (resultList.Any())
            {
                return resultList.Select(r => new DedicatedServerInfo()
                {
                    LinkID = r.IDCollegamento,
                    OrderID = r.MaxIDOrdine,
                    ServerName = r.NomeServer,
                    ServiceName = r.NomeServizio,
                    Renewable = ((r.Renewable.ToUpper().Trim() == "YES") ? true : false)
                }).ToList();
            }

            return null;
        }

        public List<HousingServerInfo> GetHousingServerList(string login)
        {
            var result = dal.ArubaTechnorailContext.USP_DedicatedServers_GetHousingServerList(login);

            if (result == null)
                return null;

            var resultList = result.ToList();

            if (resultList.Any())
            {
                return resultList.Select(r => new HousingServerInfo()
                {
                    LinkID = r.IDCollegamento,
                    OrderID = r.MaxIDOrdine,
                    ServerName = r.NomeServer,
                    ServiceName = r.NomeServizio,
                    Renewable = ((r.Renewable.ToUpper().Trim() == "YES") ? true : false)
                }).ToList();
            }
               
            return null;
        }

        public List<VPSInfo> GetVPSList(string login)
        {
            var result = dal.ArubaTechnorailContext.USP_DedicatedServers_GetVPSList(login);
            
            if (result == null)
                return null;

            var resultList = result.ToList();

            if (resultList.Any())
            {
                return resultList.Select(r => new VPSInfo()
                {
                    LinkID = r.idcollegamento,
                    OrderID = r.idordine,                    
                    Renewable = ((r.Renewable.ToUpper().Trim() == "YES") ? true : false)
                }).ToList();
            }

            return null;
        }

        public List<ServerDetailInfo> GetServerDetail(int? serverID, string description)
        {
            var result = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerDetail(serverID, description);

            if (result != null && result.Any())
            {
                return result.Select(r => new ServerDetailInfo()
                {
                    DescriptionArt=r.descrizioneArt,
                    DescriptionFullArt=r.DescrizioneFullArt
                }).ToList();
            }
            else
            {
                return null;
            }
        }

    }
}
