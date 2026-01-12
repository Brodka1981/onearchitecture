using Aruba.Business.DTO;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Model
{
    public class TECHNORAIL_ModelInterface
    {
        ArubaTechnorailDAL dal;

        public TECHNORAIL_ModelInterface(string connectionString, string providerName)
        {
            dal = new ArubaTechnorailDAL(connectionString, providerName);
        }

        public TransationResult InsertOrder(int articleID, int customerID, string paymentType, DateTime? orderDate, int? rivAna, string ipAddress)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciOrdine(articleID, customerID, paymentType, orderDate, rivAna, ipAddress, returnValue, descErrore);

            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertDedicatedServer(string serverPassword, string serverName, int? loginID, int? loginTempID, int? anagIntID, int? artBandaID, int? artSoID, bool? purchasedServer, int? articleServiceID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciServerDedicato(serverPassword, serverName, loginID, loginTempID, anagIntID, artBandaID, artSoID, purchasedServer, articleServiceID, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertHousing(int? loginID, string serverName, int? actualBandwidth, int? anagIntID, int? artBandwidthID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciHousing(loginID, serverName, actualBandwidth, anagIntID, artBandwidthID, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertOrderedPackages(int? packageID, decimal? packagePrice)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_PacchettiOrdinati_Inserisci(packageID, packagePrice, descErrore, returnValue);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }

        public TransationResult InsertItem(int? orderID, int? itemID, int? saleAreaID, int? anagFatID, decimal? cost, decimal? futureCost, int? duration, int? quantity, int? linkID, int? renew, int? orderedPackageID, int? saleTypeID)
        {
            var transationResult = new TransationResult();
            var returnValue = new ObjectParameter("return", typeof(int));
            var descErrore = new ObjectParameter("descErrore", typeof(string));
            dal.ArubaTechnorailContext.USP_InserisciItem(orderID, itemID, saleAreaID, anagFatID, cost, futureCost, duration, quantity, linkID, renew, orderedPackageID, saleTypeID, returnValue, descErrore);
            transationResult.ReturnValue = Convert.ToInt32(returnValue.Value);
            transationResult.DescErrore = descErrore.Value.ToString();
            return transationResult;
        }
    }
}
