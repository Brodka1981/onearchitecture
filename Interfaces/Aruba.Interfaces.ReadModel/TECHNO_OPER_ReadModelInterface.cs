using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using Aruba.Business.ReadModel.TECHNORAIL.OperatorServiceInfo;
using Aruba.Interfaces.Common;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using Aruba.Technorail.DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;

namespace Aruba.Interfaces.ReadModel
{
    public class TECHNO_OPER_ReadModelInterface : ModelInterfaceBase
    {
        ArubaTechnorailDAL dal = new ArubaTechnorailDAL();

        public TECHNO_OPER_ReadModelInterface(UserContext userContext) : base(userContext) { }

        public List<DedicatedServerId> GetDedicatedServerIds(string ipAddress, int? orderId, string serverName)
        {
            return dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerIds(ipAddress, orderId, serverName).Select(id => new DedicatedServerId
            {
                ServerId = id.IDCollegamento.Value,
                ServerArticleId = id.IDArticolo.Value
            }).ToList();
        }

        public DedicatedServerInfo GetDedicatedServerInfo(int serverId, int serverArticleId)
        {
            return dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerInfo(serverId, serverArticleId).Select(server => new DedicatedServerInfo
            {
                ServerId = server.IDServer.Value,
                ServerArticleId = serverArticleId,
                ServerType = server.ServerType,
                IsActive = server.ServerAttivo ?? false,
                IsOffline = server.ServerOffline ?? false,
                IsSpianato = server.ServerSpianato,
                IsAcquistato = server.ServerAcquistato,
                ActivationDate = server.ServerDataAttivazione,
                ExpirationDate = server.ServerDataScadenza,
                ServerUserName = server.ServerUserName,
                ServerStatusOptin = server.ServerStatusOptin,
                HardwareDescription = server.ServerHardware,
                BandwidthDescription = server.ServerBandwidth,
                OperatingSystemDescription = server.ServerOperatingSystem,
                CustomerId = server.IDAnagrafica,
                CustomerName = server.AnagraficaNome,
                CustomerCognomeRs = server.AnagraficaCognomeRs,
                IsCustomerCompany = server.AnagraficaFlagAzPr ?? false,
                CustomerFiscalCodeOrVatNumber = server.AnagraficaCodFisPI,
                CustomerAddress = server.AnagraficaIndirizzo,
                CustomerCity = server.AnagraficaComune,
                CustomerPostalCode = server.AnagraficaCap,
                CustomerProvince = server.AnagraficaPr,
                CustomerTelephoneNumber = server.AnagraficaTel,
                CustomerEmailAddress = server.AnagraficaEmail,
                CustomerFaxNumber = server.AnagraficaFax,
                CustomerLogin = server.AnagraficaLogin,
                IpClass = server.ClasseIP,
                IpDescription = server.DescrizioneIP,
                ServerPassword = GetServicePasswordAruba(server.IDServer.Value, CerberoServiceType.DedicatedServer),
                ServerOfflineDate = server.DataOffline,
                ServerDeletedDate = server.DataEliminazioneServer,
                ServerPosition = server.PosizioneArmadio,
                SwitchPosition = server.Porta_Switch,
                Rack = server.Rack,
                PositionInRack = server.PositionInRack,
                Room = server.Room,
                IslandID = server.IslandID,
                IslandCode = server.IslandCode,
                IslandDescription = server.IslandDescription,
                ServerPositionID = server.ServerPositionID,
                RowServePosition = server.RowServePosition,
                ServerFarmID = server.ServerFarmID,
                ServerFarmCode = server.ServerFarmCode,
                ServerFarmName = server.ServerFarmName,
                IpAddresses = dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerIpAddresses(serverId, serverArticleId).Select(ipAddress => new DedicatedServerIpAddressInfo
                {
                    IpAddress = ipAddress.IPAddress,
                    IsPrimary = ipAddress.FlagPrimario ?? false,
                    IsFirewall = ipAddress.FlagFireWall ?? false,
                    IsRemote = ipAddress.FlagControlloRemoto ?? false,
                    IsToRevoke = ipAddress.FlagDaRevocare ?? false
                }).ToList(),
                DedicatedServerNotes = dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerNotes(serverId, server.serverNomeTabServizio).Select(note => new DedicatedServerNotes
                {
                    Operatore = note.Operatore,
                    Testo = note.Testo,
                    DataInserimento = note.DataInserimento,
                }).ToList(),


                //implementazione inizio
                ItemsServer = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerSchedaItems(serverId, server.serverNomeTabServizio).Select(itm => new DedicatedServerItems
                {
                    ItemId = itm.iditems,
                    DescrizioneItem = itm.descrizioneart,
                }).ToList(),

                NewItemsServer = dal.ArubaTechnorailContext.USP_DedicatedServers_GetServerSchedaNewItems(serverId).Select(itm => new DedicatedServerItems
                {
                    ItemId = itm.iditems,
                    DescrizioneItem = itm.descrizioneart,
                }).ToList(),
                //implementazione fine



            }).SingleOrDefault();
        }

        public List<DedicatedServerToActivate> GetDedicatedServerToActivate()
        {
            return dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerToActivate().Select(ds => new DedicatedServerToActivate
            {
                ServerId = ds.IDOrdine,
                IdOrdine = ds.IDOrdine,
                CustomerName = ds.Nome,
                CustomerCognomeRs = ds.CognomeRs,
                DescrizioneArt = ds.DescrizioneArt,
                IdMultiOrdine = String.IsNullOrEmpty(ds.IdMultiOrdine) ? ds.IdMultiOrdine : ds.IdMultiOrdine.Trim()
            }).ToList();
        }

        public List<ItemsOrdine> GetDedicatedServerToActivateDetails(string idOrdineList)
        {
            return dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerToActivateDetail(idOrdineList).Select(d => new ItemsOrdine
            {
                IdItems = d.iditems,
                Articolo = d.IDArticolo.Value,
                IdOrdine = d.IDOrdine.Value,
                Descrizione = d.Descrizione,
            }).ToList();
        }

        public string GetServicePasswordAruba(int serviceId, CerberoServiceType serviceType)
        {

            var serviceManager = new ServiceManager();
            var cerberoSecClient = serviceManager.GetCerberoSecService();

            var result = cerberoSecClient.GetServicePasswordAruba(new ServiceReferences.CerberoSecService.GetServicePasswordRequest
            {
                Authorization = new ServiceReferences.CerberoSecService.CerberoAuthorization
                {
                    CerberoUsr = ConfigurationManager.AppSettings["CerberoSecUser"],
                    CerberoKey = ConfigurationManager.AppSettings["CerberoSecKey"]
                },
                Data = new ServiceReferences.CerberoSecService.GetServicePasswordRequestData
                {
                    externalServiceID = serviceId,
                    ServiceTypeID = (int)serviceType
                },
                IPRequest = "127.0.0.1"
            });

            if (result.ResponseResult.Success == true)
            {
                string password = "";

                var servicePasswords = result.ResponseData.ServicePassword;
                // we get item from index=1, according to get SD (for SD and VPS index=1, for Housing index=0)
                if (servicePasswords.Length > 1)
                {
                    password = !string.IsNullOrWhiteSpace(servicePasswords[1].passwordValue)
                        ? servicePasswords[1].passwordValue
                        : servicePasswords[0].passwordValue;
                }
                else if (servicePasswords.Length == 1)
                {
                    password = servicePasswords[0].passwordValue;
                }

                return password;
            }

            return null;

        }

        public DedicatedServerPosition GetServerListByRackPosition(int serverFarmCode, int? islandCode, string room, string row, int? rack, bool? attivo, bool? spianato, bool? staccato)
        {
            var serverList = dal.ArubaTechnorailContext.USP_OperatorArea_GetServerListByRackPosition(serverFarmCode, islandCode, room, row, rack, attivo, spianato, staccato).ToList();

            DedicatedServerPosition adminList;

            adminList = serverList.Select(x => new DedicatedServerPosition()
            {
                ServerFarmName = x.ServerFarmName,
                Island = islandCode != null ? x.Island : null,
                Room = !string.IsNullOrWhiteSpace(room) ? x.Room : null,
                Row = !string.IsNullOrWhiteSpace(row) ? x.Row : null,
                Rack = rack != null ? (int?)x.Rack : null,
                AdminList = serverList.Select(s => s.NomeServer).ToList()
            }).FirstOrDefault();

            return adminList;
        }

        public List<DedicatedServerInfoRiavii> GetRiavviiSD_Position()
        {
            return dal.ArubaTechnorailContext.USP_OperatorArea_GetRiavviiSD_Position().Select(x => new DedicatedServerInfoRiavii()
            {
                IDArticolo = x.IDArticolo,
                IdTabServizio = x.IdTabServizio,
                IdRiavvio = x.IdRiavvio,
                IslandCode = x.IslandCode,
                IslandDescription = x.IslandDescription,
                IslandID = x.IslandID,
                PositionInRack = x.PositionInRack,
                ServerFarmID = x.ServerFarmID,
                ServerFarmCode = x.ServerFarmCode,
                ServerFarmName = x.ServerFarmName,
                ServerPositionID = x.ServerPositionID,
                NomeTabServizio = x.NomeTabServizio,
                PosizioneArmadio = x.PosizioneArmadio,
                Rack = x.Rack,
                Room = x.Room,
                RowServePosition = x.RowServePosition

            }).ToList();
        }
        public DedicatedServerInfoPosition GetDedicatedServerInfoPosition(DedicatedServerInfoRiavii dedicatedServerInfoRiavii)
        {
            return dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerInfo(dedicatedServerInfoRiavii.IdTabServizio, dedicatedServerInfoRiavii.IDArticolo).Select(server => new DedicatedServerInfoPosition
            {
                IdRiavvio = dedicatedServerInfoRiavii.IdRiavvio,
                ServerId = server.IDServer.Value,
                ServerArticleId = dedicatedServerInfoRiavii.IDArticolo.Value,
                ServerType = server.ServerType,
                IsActive = server.ServerAttivo ?? false,
                IsOffline = server.ServerOffline ?? false,
                IsSpianato = server.ServerSpianato,
                IsAcquistato = server.ServerAcquistato,
                ActivationDate = server.ServerDataAttivazione,
                ExpirationDate = server.ServerDataScadenza,
                ServerUserName = server.ServerUserName,
                ServerStatusOptin = server.ServerStatusOptin,
                HardwareDescription = server.ServerHardware,
                BandwidthDescription = server.ServerBandwidth,
                OperatingSystemDescription = server.ServerOperatingSystem,
                CustomerId = server.IDAnagrafica,
                CustomerName = server.AnagraficaNome,
                CustomerCognomeRs = server.AnagraficaCognomeRs,
                IsCustomerCompany = server.AnagraficaFlagAzPr ?? false,
                CustomerFiscalCodeOrVatNumber = server.AnagraficaCodFisPI,
                CustomerAddress = server.AnagraficaIndirizzo,
                CustomerCity = server.AnagraficaComune,
                CustomerPostalCode = server.AnagraficaCap,
                CustomerProvince = server.AnagraficaPr,
                CustomerTelephoneNumber = server.AnagraficaTel,
                CustomerEmailAddress = server.AnagraficaEmail,
                CustomerFaxNumber = server.AnagraficaFax,
                CustomerLogin = server.AnagraficaLogin,
                IpClass = server.ClasseIP,
                IpDescription = server.DescrizioneIP,
                ServerPassword = GetServicePasswordAruba(server.IDServer.Value, CerberoServiceType.DedicatedServer),
                ServerOfflineDate = server.DataOffline,
                ServerDeletedDate = server.DataEliminazioneServer,
                ServerPosition = server.PosizioneArmadio,
                SwitchPosition = server.Porta_Switch,
                PosizioneArmadio = dedicatedServerInfoRiavii.PosizioneArmadio,
                Rack = dedicatedServerInfoRiavii.Rack,
                PositionInRack = dedicatedServerInfoRiavii.PositionInRack,
                Room = dedicatedServerInfoRiavii.Room,
                IslandID = dedicatedServerInfoRiavii.IslandID,
                IslandCode = dedicatedServerInfoRiavii.IslandCode,
                IslandDescription = dedicatedServerInfoRiavii.IslandDescription,
                ServerPositionID = dedicatedServerInfoRiavii.ServerPositionID,
                RowServePosition = dedicatedServerInfoRiavii.RowServePosition,
                ServerFarmID = dedicatedServerInfoRiavii.ServerFarmID,
                ServerFarmCode = dedicatedServerInfoRiavii.ServerFarmCode,
                ServerFarmName = dedicatedServerInfoRiavii.ServerFarmName,
                IpAddresses = dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerIpAddresses(dedicatedServerInfoRiavii.IdTabServizio, dedicatedServerInfoRiavii.IDArticolo).Select(ipAddress => new DedicatedServerIpAddressInfo
                {
                    IpAddress = ipAddress.IPAddress,
                    IsPrimary = ipAddress.FlagPrimario ?? false,
                    IsFirewall = ipAddress.FlagFireWall ?? false,
                    IsRemote = ipAddress.FlagControlloRemoto ?? false,
                    IsToRevoke = ipAddress.FlagDaRevocare ?? false
                }).ToList()

            }).SingleOrDefault();
        }

        public List<DedicatedServerInfo> GetDedicatedServerIdsBylistType(string listType)
        {
            dal.ArubaTechnorailContext.Database.CommandTimeout = 60 * 6;
            return dal.ArubaTechnorailContext.USP_OperatorArea_GetIdCollByCodListe(listType).Select(server => new DedicatedServerInfo
            {
                ServerId = server.IDServer.Value,
                ServerArticleId = server.IDArticolo,
                ServerType = server.ServerType,
                IsActive = server.ServerAttivo ?? false,
                IsOffline = server.ServerOffline ?? false,
                IsSpianato = server.ServerSpianato,
                IsAcquistato = server.ServerAcquistato,
                ActivationDate = server.ServerDataAttivazione,
                ExpirationDate = server.ServerDataScadenza,
                ServerUserName = server.ServerUserName,
                ServerStatusOptin = server.ServerStatusOptin,
                HardwareDescription = server.ServerHardware,
                BandwidthDescription = server.ServerBandwidth,
                OperatingSystemDescription = server.ServerOperatingSystem,
                CustomerId = server.IDAnagrafica,
                CustomerName = server.AnagraficaNome,
                CustomerCognomeRs = server.AnagraficaCognomeRs,
                IsCustomerCompany = server.AnagraficaFlagAzPr ?? false,
                CustomerFiscalCodeOrVatNumber = server.AnagraficaCodFisPI,
                CustomerAddress = server.AnagraficaIndirizzo,
                CustomerCity = server.AnagraficaComune,
                CustomerPostalCode = server.AnagraficaCap,
                CustomerProvince = server.AnagraficaPr,
                CustomerTelephoneNumber = server.AnagraficaTel,
                CustomerEmailAddress = server.AnagraficaEmail,
                CustomerFaxNumber = server.AnagraficaFax,
                CustomerLogin = server.AnagraficaLogin,
                IpClass = server.ClasseIP,
                IpDescription = server.DescrizioneIP,
                ServerPassword = GetServicePasswordAruba(server.IDServer.Value, CerberoServiceType.DedicatedServer),
                ServerOfflineDate = server.DataOffline,
                ServerDeletedDate = server.DataEliminazioneServer,
                ServerPosition = server.PosizioneArmadio,
                SwitchPosition = server.Porta_Switch,
                Rack = server.Rack,
                PositionInRack = server.PositionInRack,
                Room = server.Room,
                IslandID = server.IslandID,
                IslandCode = server.IslandCode,
                IslandDescription = server.IslandDescription,
                ServerPositionID = server.ServerPositionID,
                RowServePosition = server.RowServePosition,
                ServerFarmID = server.ServerFarmID,
                ServerFarmCode = server.ServerFarmCode,
                ServerFarmName = server.ServerFarmName,
                IpAddresses = dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerIpAddresses(server.IDServer, server.IDArticolo).Select(ipAddress => new DedicatedServerIpAddressInfo
                {
                    IpAddress = ipAddress.IPAddress,
                    IsPrimary = ipAddress.FlagPrimario ?? false,
                    IsFirewall = ipAddress.FlagFireWall ?? false,
                    IsRemote = ipAddress.FlagControlloRemoto ?? false,
                    IsToRevoke = ipAddress.FlagDaRevocare ?? false
                }).ToList(),
                DedicatedServerNotes = dal.ArubaTechnorailContext.USP_OperatorArea_GetDedicatedServerNotes(server.IDServer, server.serverNomeTabServizio).Select(note => new DedicatedServerNotes
                {
                    Operatore = note.Operatore,
                    Testo = note.Testo,
                    DataInserimento = note.DataInserimento,
                }).ToList(),

            }).ToList();
        }

        public List<string> GetDedicatedServerUpDowngrade()
        {
            return dal.ArubaTechnorailContext.USP_DedicatedServers_GetUpDowngrade().ToList();
        }


        public List<int> GetOrdersByMultiorder(List<string> ordersId)
        {
            var result = new List<int>();

            int tmpOrderId;

            foreach (var orderId in ordersId)
            {
                var orderFounds = dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetOrdersByMultiorder(orderId).ToList();

                if (orderFounds.Count > 0)
                    result.AddRange(orderFounds.Select(o => o.ToInt()));
                else if (int.TryParse(orderId, out tmpOrderId))
                {
                    result.Add(tmpOrderId);
                }
            }

            return result;
        }

        public List<int> GetPaymentIds(Business.DTO.PaymentType paymentType, string paymentDetails, DateTime paymentDate, decimal amount, decimal? rateCost, decimal? netCost, string Vcc, string PostOffice, DateTime? bulletinDate, string bulletinRef, string cro, DateTime? accountDate)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetPaymentIds(paymentType.ToString(), paymentDetails, paymentDate, amount, rateCost, netCost, Vcc, PostOffice, bulletinDate, bulletinRef, cro, accountDate).Select(x => x.Value).ToList();
        }

        public List<GetPayments_Result> GetPayments(string paymentType, string paymentDetails, DateTime paymentDate, decimal amount, List<int> ordersId, decimal? rateCost, decimal? netCost)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetPayments(paymentType, paymentDetails, paymentDate, amount, string.Join(",", ordersId), rateCost, netCost).ToList()
                .Select(payment => new GetPayments_Result
                {
                    OrderId = payment.OrderId,
                    CollectionDate = payment.CollectionDate,
                    AmountPaid = payment.AmountPaid,
                    DataPaymentId = payment.DataPaymentId,
                    IngenicoPaymentId = payment.IngenicoPaymentId,
                    IngenicoPaymentTypeId = payment.IngenicoPaymentTypeId,
                    PaymentId = payment.PaymentId,
                    PaymentType = payment.PaymentType
                }).ToList();
        }

        public bool ExistsOrderFromOrderAndAnagraphicId(int orderId, int anagraphicId)
        {
            var isExistingOrder = new ObjectParameter("return", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsExistingOrderFromOrderListAndAnagraphicId(orderId.ToString(), anagraphicId, isExistingOrder);

            return isExistingOrder.Value.ToBool();
        }

        public int? GetOrderIdByPaymentId(int paymentId)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetOrderIdByPaymentId(paymentId.ToString()).ToList().FirstOrDefault();
        }

        public bool IsAdvanceOrder(int orderId)
        {
            ObjectParameter isAdvanceOrder = new ObjectParameter("return", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsAdvanceOrder(orderId, isAdvanceOrder);

            return isAdvanceOrder.Value.ToBool();
        }

        public bool IsCanceledOrder(int orderId)
        {
            ObjectParameter isCanceledOrder = new ObjectParameter("return", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsCanceledOrder(orderId, isCanceledOrder);

            return isCanceledOrder.Value.ToBool();
        }

        public bool IsRefundOrder(int orderId)
        {
            ObjectParameter isRefundOrder = new ObjectParameter("return", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsRefundOrder(orderId, isRefundOrder);

            return isRefundOrder.Value.ToBool();
        }

        public bool IsExistingOrder(int orderId)
        {
            var isExistingOrder = new ObjectParameter("return", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsExistingOrder(orderId, isExistingOrder);

            return isExistingOrder.Value.ToBool();
        }

        public int? GetPaymentIdByOrderId(Business.DTO.PaymentType paymentType, string orderId)
        {
            if (orderId.ToUpper().StartsWith("MO"))
            {
                var orders = GetOrdersByMultiorder(new List<string> { orderId });
                int[] paymentResults = null;
                foreach (int order in orders)
                {
                    var retpagord = dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetPaymentIdByOrderId(paymentType.ToString(), order).ToList().FirstOrDefault();
                    if (retpagord.HasValue)
                    {
                        //controllo se già presente su ret
                        bool found = false;
                        if (paymentResults != null)
                        {
                            foreach (int retp in paymentResults)
                            {
                                if (retp == retpagord)
                                    found = true;
                            }
                        }
                        if (!found)
                        {
                            if (paymentResults == null)
                            {  //se ret vuoto inizializzo ret a 1
                                Array.Resize(ref paymentResults, 1);
                                paymentResults[paymentResults.Length - 1] = retpagord.Value;
                            }
                            else
                            {  //se ret pieno aggiungo una nuova stringa nell array
                                Array.Resize(ref paymentResults, paymentResults.Length + 1);
                                paymentResults[paymentResults.Length - 1] = retpagord.Value;
                            }
                        }
                    }
                }

                if (paymentResults != null && paymentResults.Length == 1)
                {
                    return paymentResults.FirstOrDefault();
                }
            }
            else
            {
                return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetPaymentIdByOrderId(paymentType.ToString(), int.Parse(orderId)).ToList().FirstOrDefault();
            }

            return null;

        }

        public decimal? GetVATRate(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_GetAliquotaIVA(orderId).ToList().FirstOrDefault();
        }

        public List<GetItemPaymentInfosByOrderid_Result> GetItemPaymentInfosByOrderid(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetItemPaymentInfosByOrderid(orderId).Select(paymentInfos =>
            new GetItemPaymentInfosByOrderid_Result
            {
                OrderId = paymentInfos.OrderId,
                ItemsId = paymentInfos.ItemsId,
                ArticleId = paymentInfos.ArticleId,
                ArticleDescr = paymentInfos.ArticleDescr,
                PaymentId = paymentInfos.PaymentId,
                AdditionalServicesId = paymentInfos.AdditionalServicesId
            }).ToList();
        }

        public int? GetArtcleCategoryIdByOrderId(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetArtcleCategoryIdByOrderId(orderId).ToList().FirstOrDefault();
        }

        public decimal GetAmountService(GetItemPaymentInfosByOrderid_Result itemPaymentInfo)
        {
            var result = 0m;

            //Chiamata a WCFGestionePagamenti
            var paymentManagementService = new ServiceReferences.ServiceManager().GetGestionePagamentiService();
            var response = paymentManagementService.CalcalaImportoServizioAsync(itemPaymentInfo.OrderId.ToString(),
                                                                                itemPaymentInfo.ItemsId.ToString(),
                                                                                itemPaymentInfo.AdditionalServicesId.ToString()).Result;


            if (response.ErrorNumber != "0")
                throw new Exception(response.ErrorDescription);

            var strResult = response.returnValue;

            if (!string.IsNullOrEmpty(strResult))
                result = Convert.ToDecimal(strResult, new CultureInfo("it-IT"));

            return result;

        }

        public List<int> GetBundleOrderIdsByOrderIds(ref List<int> explodedOrderIds, bool getAllBundleOrders)
        {
            var orderBundleIds = new List<int>();
            var resultOrderIds = new List<int>();

            using (ServiceReferences.WsBundleHosting.BundleHostingSoapClient bundleHostingService = new ServiceManager().GetBundleHostingService())
            {
                var retBundle = (ServiceReferences.WsBundleHosting.WebServiceResultOfBoolean)null;

                foreach (int orderId in explodedOrderIds)
                {
                    retBundle = bundleHostingService.IsBundleByIDOrdineAsync(orderId).Result;

                    if (retBundle.Success)
                    {
                        if (retBundle.Value)
                        {
                            var ordinePadre = bundleHostingService.GetIDOrdinePadreBundleByIDOrdineAsync(orderId).Result;

                            if (!ordinePadre.Success)
                                throw new Exception(ordinePadre.ResultMessage);

                            if (getAllBundleOrders)
                            {
                                var allBundleOrdersByOrderId = bundleHostingService.GetAllBundleOrdersByIDOrdineAsync(ordinePadre.Value).Result;

                                if (!allBundleOrdersByOrderId.Success)
                                    throw new Exception(allBundleOrdersByOrderId.ResultMessage);

                                orderBundleIds.AddRange(allBundleOrdersByOrderId.Value);
                            }

                            if (!resultOrderIds.Contains(ordinePadre.Value))
                                resultOrderIds.Add(ordinePadre.Value);

                            //if (dt.Select("IDOrdine=" + ordinePadre.Value.ToString()).Length == 0)
                            //    riga["IDOrdine"] = ordinePadre.Value.ToString();
                            //else
                            //    continue;
                        }
                        else
                        {
                            resultOrderIds.Add(orderId);
                            //riga["IDOrdine"] = idOrdineTmp;
                        }
                    }
                    else
                    {
                        resultOrderIds.Add(orderId);
                        //riga["IDOrdine"] = idOrdineTmp;
                    }

                }
            }

            explodedOrderIds.AddRange(orderBundleIds);
            explodedOrderIds = new List<int>(explodedOrderIds.Distinct());

            return resultOrderIds;

        }

        public InfoBundleOrder_Result CheckIsBundleHostingByOrderId(int orderId)
        {
            try
            {
                var bundleHostingService = new ServiceManager().GetBundleHostingService();
                var response = bundleHostingService.CheckIsBundleHostingByIDOrdineAsync(orderId);
                if (!response.Result.Success)
                    throw new Exception($"Status: '{response.Status}', ResultCode: '{response.Result.ResultCode}', ResultMessage: '{response.Result.ResultMessage}'");

                var result = response.Result.Value;
                return new InfoBundleOrder_Result { ParentOrderId = result.IdOrdinePadre, IsBundle = result.IsBundle };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CHECKISBUNDLE_HOSTING.AddPar(ex.Message));
            }
        }

        public int GetMainOrderBySecondary(int orderId)
        {
            var infoBundle = CheckIsBundleHostingByOrderId(orderId);

            var errorDescription = new ObjectParameter("errorDescription", typeof(string));
            var @return = new ObjectParameter("return", typeof(int));

            var outputOrderId = new ObjectParameter("orderId", typeof(int));

            var res = dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetMainOrderBySecondary(infoBundle.IsBundle ? infoBundle.ParentOrderId : orderId, infoBundle.IsBundle, outputOrderId, errorDescription, @return);

            var orderIdOutput = outputOrderId.Value.ToInt();

            if (orderIdOutput <= 0)
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_GETMAINORDERBYSECONDARY);

            return orderIdOutput;
        }

        public bool IsExistingIngenicoPaymentRefund(string ingenicoPaymentId)
        {
            var isExistingRefund = new ObjectParameter("return", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsExistingIngenicoPaymentId(ingenicoPaymentId, isExistingRefund);

            return isExistingRefund.Value.ToBool();
        }

        public GetReformulatedOrder_Result GetReformulatedOrder(int orderId)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetReformulatedOrder(orderId).Select(x => new GetReformulatedOrder_Result()
            {
                CanceledOrderId = x.CanceledOrderId,
                InsertDate = x.InsertDate,
                InsertionOperator = x.InsertionOperator,
                ReformulatedOrderId = x.ReformulatedOrderId
            }).SingleOrDefault();
        }

        public GetCloudOrderData_Result GetCloudOrderData(int orderId)
        {
            var errorDescription = new ObjectParameter("errorDescription", typeof(string));
            var @return = new ObjectParameter("return", typeof(int));
            var res = dal.ArubaTechnorailContext.USP_PaymentReconciliation_FindCloudOrderData(orderId, errorDescription, @return).ToList();

            var rc = @return.Value.ToInt();
            if (rc < 0)
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CLOUDORDERDATA_NOT_FOUND.AddPar(errorDescription.Value ?? string.Empty));

            if (res.Count > 1)
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CLOUDORDERDATA_NOT_FOUND.AddPar("More cloud order found"));

            if (res.Count == 0)
                throw new WorkflowOperationException(MessageCodesPaymentReconciliation.ERR_CLOUDORDERDATA_NOT_FOUND.AddPar($"No cloud order found for OrderId: {orderId}"));

            return res.Select(item => new GetCloudOrderData_Result
            {
                OrderId = item.OrderId,
                ItemsId = item.ItemsId,
                ArticleId = item.ArticleId,
                ClosingInvoiceFlag = item.ClosingInvoiceFlag,
                Cost = item.Cost,
                OrderArticleId = item.OrderArticleId.Value.ToInt(),
                TaxRateid = item.TaxRateid,
                TaxRatePercentage = item.TaxRatePercentage
            }).SingleOrDefault();
        }

        public List<MultiSearchResult> GetMultiSearchData(int? idAnagrafica, bool? includeCanceled, string login, string orderId, int? orderType, string filter)
        {
            return dal.ArubaTechnorailContext.USP_MultiSearch_OrdiniByAnagrafica_Core(idAnagrafica, includeCanceled, login, orderId, orderType, filter).Select(data => new MultiSearchResult
            {
                OrderId = data.IDOrdine,
                MultiOrderId = data.IDMultiordine,
                ArticleId = data.IDarticolo,
                ArticleDescription = data.DescrizioneArt,
                ServiceId = data.IDServizio,
                ServiceName = data.NomeServizio,
                ServiceCategory = data.NometabServizio,
                Status = data.status,
                CustomerId = data.IdAnagrafica,
                Login = data.Login
            }).ToList();
        }

        public bool CheckMigratedOrdersByOrderId(string orderId)
        {
            var isMigratedOrder = new ObjectParameter("returnValue", typeof(bool));
            dal.ArubaTechnorailContext.USP_CheckOrdiniMigrati_ByIdOrdine(orderId, @isMigratedOrder);

            return isMigratedOrder.Value.ToBool();
        }

        #region MyDatacenter

        public List<OperatorAreaMyDatacenterServiceToEnable> GetMyDatacenterServicesToEnable()
        {
            dal.ArubaTechnorailContext.Database.CommandTimeout = 180;
            var services = dal.ArubaTechnorailContext.USP_OperatorArea_GetServicesToEnable().ToList();
            var result = new List<OperatorAreaMyDatacenterServiceToEnable>();
            var result2 = new List<OperatorAreaMyDatacenterServiceToEnable>();

            var orders = services.Select(x => x.OrderID).Distinct().ToList();
            foreach (var order in orders)
            {
                result.Add(new OperatorAreaMyDatacenterServiceToEnable(services.Where(x => x.OrderID == order).ToList()));








            }


            result = result.OrderBy(x => x.OrderID).ToList();

            return result;
        }


        public List<OperatorAreaMyDatacenterExpiredService> GetMyDatacenterExpiredServices(string listID)
        {
            var services = dal.ArubaTechnorailContext.USP_OperatorArea_GetExpiredServicesList(listID.ToUpper());

            var result = services.Select(x => new OperatorAreaMyDatacenterExpiredService(x)).ToList();

            return result;
        }

        public OperatorAreaMyDatacenterServiceDetails GetMyDatacenterServiceDetail(string serviceName)
        {
            OperatorAreaMyDatacenterServiceDetails result = null;

            List<USP_OperatorArea_GetServiceDetail_Result> service = dal.ArubaTechnorailContext.USP_OperatorArea_GetServiceDetail(serviceName).ToList();

            if(service != null)
            {
                result = new OperatorAreaMyDatacenterServiceDetails(service);
            }
            
            return result;
        }

        public List<OperatorAreaMyDatacenterMOService> GetMyDatacenterMultiOrder(string multiOrderID)
        {
            var services = dal.ArubaTechnorailContext.USP_OperatorArea_GetMultiOrderInfo(multiOrderID);

            var result = services.Select(x => new OperatorAreaMyDatacenterMOService(x)).ToList();

            return result;
        }


        #endregion


        public Communication_Result FindCommunication(Business.DTO.PaymentType paymentType, string postOffice, string bulletinRef, DateTime bulletinDate, decimal? paidAmount, string vCY, string cRO)
        {
            //FindCommunication_Result result = new FindCommunication_Result();

            var res = dal.ArubaTechnorailContext.USP_PaymentReconciliation_FindCommunicationByPaymentDetails(paymentType.ToString(), postOffice, bulletinRef, bulletinDate, paidAmount, vCY, cRO).ToList();

            var result = new Communication_Result();

            if (res.Count > 0)
            {
                result.CommunicationExists = true;
                result.CommunicationId = res.First().IdCommunicationsDataPayment;


                foreach (var communication in res)
                {
                    if (communication.OrderID != null)
                        result.OrderIds.Add(communication.OrderID.ToString());
                    else
                        result.OrderIds.Add(communication.Multiorder.ToString().ToUpper());
                }

              



            }


            return result;

        }

        public bool CheckAccountDate(string paymentId)
        {
            var exists = new ObjectParameter("exists", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_CheckAccountDate(paymentId, @exists);

            return exists.Value.ToBool();
        }


        public string FindProgressiveFlowByPaymentId(int paymentId)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_FindProgressiveFlowByPaymentId(paymentId).ToList().FirstOrDefault();
        }


        public decimal? GetAmountByPaymentId(int paymentId)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetAmountByPaymentId(paymentId).ToList().FirstOrDefault();
        }

        public bool CheckExistsPayment(Business.DTO.PaymentType paymentType, DateTime? accountDate, decimal? paidAmount, string vCC, string postOffice, string cRO, string bulletinRef, string progressiveLoad)
        {
            var exists = new ObjectParameter("exists", typeof(bool));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_CheckExistsPayment(accountDate, paidAmount, vCC, postOffice, @exists, paymentType.ToString(), cRO, bulletinRef, progressiveLoad);
         return exists.Value.ToBool();
        }

        public string GetCroByPaymentId(int paymentid)
        {
            var Cro = new ObjectParameter("return", typeof(string));
            dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetCroByPaymentId(paymentid, @Cro);

            return Cro.Value.ToString();
        }

        public List<int> GetTelematicPaymentIds(string progressiveLoad, string bulletinRef, DateTime? bullettinDate, string postOffice, decimal? amount, DateTime? accountDate)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetTelematicPaymentIds(progressiveLoad, bulletinRef, bullettinDate, postOffice, amount, accountDate).Select(x => x.Value).ToList();
        }

        public List<int> GetPaymentIdsByProgressive(Business.DTO.PaymentType paymentType, string progressiveLoad, string bullettinRef, DateTime? bullettinDate, string PostOffice, decimal? Amount)
        {
            return dal.ArubaTechnorailContext.USP_PaymentReconciliation_GetPaymentIdsByProgressive(paymentType.ToString(), progressiveLoad, bullettinRef, bullettinDate, PostOffice, Amount).Select(x => x.Value).ToList();
        }

        public bool CheckExistOrderForDuplicate(string orderId, DateTime bulletinDate)
        {
            var exists = new ObjectParameter("exists", typeof(bool));


            var isValid = false;

            if (!orderId.StartsWith("MO", StringComparison.InvariantCultureIgnoreCase))
            {
                dal.ArubaTechnorailContext.USP_PaymentReconciliation_CheckExistOrderForDuplicate(int.Parse(orderId), bulletinDate, @exists);
                isValid = exists.Value.ToBool();
            }
            else
            {   // trattasi di MultiOrdine
                var allValid = true;

                var orders = GetOrdersByMultiorder(new List<string> { orderId });

                foreach (int order in orders)
                {
                    dal.ArubaTechnorailContext.USP_PaymentReconciliation_CheckExistOrderForDuplicate(order, bulletinDate, @exists);
                    allValid = allValid && exists.Value.ToBool();
                }

                isValid = allValid;
            }

            return isValid;


        }

        public bool IsValidOrder(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return false;

            var ret = new ObjectParameter("return", typeof(bool));

            var isValid = false;

            if (!orderId.StartsWith("MO", StringComparison.InvariantCultureIgnoreCase))
            {
                dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsValidOrder(int.Parse(orderId), @ret);
                isValid = ret.Value.ToBool();
            }
            else
            {   // trattasi di MultiOrdine
                var allValid = true;
                
                var orders = GetOrdersByMultiorder(new List<string> { orderId });
                
                foreach (int order in orders)
                {
                    dal.ArubaTechnorailContext.USP_PaymentReconciliation_IsValidOrder(order, @ret);
                    allValid = allValid && ret.Value.ToBool();
                }

                isValid = allValid;
            }

            return isValid;
        }    }
}
