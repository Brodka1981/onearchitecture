using Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System.Collections.Generic;
using System.Configuration;

namespace Aruba.Workflow.Connectivity.Common
{
    public class CatalogResolver
    {
        private const string CatalogBrandCode = "Aruba";
        private const string CatalogCategoryCode = "CONNECTIVITY";
        private static readonly string CurrentPriceListCode = ConfigurationManager.AppSettings.Get("Connectivity.Catalog.PriceListCode"); // null means that the latest pricelist will be used

        private readonly COMM_ReadModelInterface readModelInterface;

        private readonly Dictionary<string, Catalog> cachedCatalogs = new Dictionary<string, Catalog>();
        private string defaultPriceListCode = null;

        public CatalogResolver(COMM_ReadModelInterface readModelInterface)
        {
            this.readModelInterface = readModelInterface;
        }

        public Catalog GetCatalog(string priceListCode = null)
        {
            if (string.IsNullOrWhiteSpace(priceListCode))
            {
                priceListCode = CurrentPriceListCode;
            }

            if (string.IsNullOrWhiteSpace(priceListCode))
            {
                priceListCode = defaultPriceListCode;
            }

            if (string.IsNullOrWhiteSpace(priceListCode))
            {
                priceListCode = null; // normalize whitespaces to null
            }

            Catalog catalog;
            if (priceListCode == null || !cachedCatalogs.TryGetValue(priceListCode, out catalog))
            {
                catalog = CacheCatalog(priceListCode);
            }

            return catalog;
        }

        private Catalog CacheCatalog(string priceListCode)
        {
            Catalog catalog = readModelInterface.GetCatalog(null, CatalogBrandCode, CatalogCategoryCode, false, null, priceListCode);
            if (catalog == null) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CATALOG_PRICELISTNOTFOUND.AddPar(priceListCode ?? "(not specified)"));

            string catalogPriceListCode = catalog.PriceList.PriceListCode;

            if (!cachedCatalogs.ContainsKey(catalogPriceListCode)) // don't overwrite already retrieved catalogs
            {
                cachedCatalogs[catalogPriceListCode] = catalog;
            }

            if (string.IsNullOrWhiteSpace(priceListCode)) // if we are retrieving catalog for default price list then save default price list code for later use
            {
                defaultPriceListCode = catalogPriceListCode;
            }

            return catalog;
        }
    }
}