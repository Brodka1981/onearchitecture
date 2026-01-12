using System;
using System.Configuration;
using System.Linq;
using Aruba.Business.DTO;
using Aruba.Interfaces.Model;
using Aruba.Managment.DAL.FullDAL;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.DcServices.WFOffer
{
    public class OPImportOffers : OperationBase<DTO.ImportOffersInput, ReadModel.ImportOffersOutput, NullWorkflowOperationValidator<DTO.ImportOffersInput>>
    {
        public OPImportOffers(DTO.ImportOffersInput parameter) : base(parameter) { }

        public override bool CanReverse { get { return false; } }

        public override bool CanRetry { get { return true; } }

        public override void Run()
        {
            var confModelInterface = new CONF_ModelInterface(UserContext);

            try
            {
                Import();

                //Update cacheManager
                var cacheManagerConfig = new CacheManagerConfig()
                {
                    CacheDate = DateTime.Now,
                    CacheName = "GetCatalog",
                    CompanyCode = "ARUBA"
                };

                confModelInterface.UpdateCacheDateForCompany(cacheManagerConfig);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffer.ERR_IMPORT_OFFERS_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {

        }

        private void Import()
        {
            var techdal = new ArubaTechnorailDAL();
            var arubadal = new ArubaCommSysFullDAL();

            using (var transaction = arubadal.Context.Database.BeginTransaction())
            {
                try
                {
                    var brand = arubadal.Context.GetBrands("ARUBA").First(x => x.BrandCode.ToUpperInvariant() == "ARUBA");

                    var productcategories = arubadal.Context.ImportOffersGetCategories().ToList();
                    if (productcategories.Count < 7)
                        throw new Exception("Missing categories");

                    // Initial clean up
                    arubadal.Context.ImportOffersWipePriceListElements();

                    // Import root products
                    int index = 1;
                    var servers = techdal.ArubaTechnorailContext.GetServerDedicati_Server().ToList();
                    foreach (var server in servers)
                    {
                        arubadal.Context.ImportOffersInsertProducts(server.IDServer, server.IDStato, server.NomeOfferta, server.DescrizioneServer, server.Memoria, server.Processore, server.HardDisk, server.Raid,
                            server.Alimentatori, server.CostoAttivazione, server.CostoMensile, server.NumeroCore, server.NumeroSocket, server.DataScadenzaOfferta, index,
                            server.Numero_Min_Core_Win2016, server.Numero_Min_Core_SqlLicence, server.HideNoSO ? "si" : "no", server.ImportoSetupfee, server.NrCalcoloMesiSetupfee);
                        index++;
                    }

                    // Import addons
                    var addons = techdal.ArubaTechnorailContext.ImportOffers_GetAddons().ToList();

                    var additionalAddons = (ConfigurationManager.AppSettings["OPImportOffers.AdditionalAddons"] ?? string.Empty);
                    if (!string.IsNullOrEmpty(additionalAddons))
                    {
                        var addtionalAddonsMapping = arubadal.Context.GetProductTechnorailMappingArticleIDs(additionalAddons).ToList();
                        if (additionalAddons != null && additionalAddons.Any())
                            addons.AddRange(addtionalAddonsMapping.Select(x => new ImportOffers_GetAddons_Result() { Codice = x.ProductCode, IDArticolo = x.TechnorailID }));
                    }

                    foreach (var addon in addons)
                        arubadal.Context.ImportOffersInsertAddon(addon.IDArticolo);

                    // Manage addons
                    arubadal.Context.ImportOffersManageAddons();

                    // Import mappings
                    var mcategorycodes = new string[] { "TSSD", "TSM", "TSWM", "BF", "BC" };
                    var mproductcategories = arubadal.Context.ImportOffersGetCategoriesForMappings().ToList();
                    var dedicati = mproductcategories.FirstOrDefault(c => c.ProductCategoryCode == mcategorycodes[0]);
                    var managed = mproductcategories.FirstOrDefault(c => c.ProductCategoryCode == mcategorycodes[1]);
                    var webmatrix = mproductcategories.FirstOrDefault(c => c.ProductCategoryCode == mcategorycodes[2]);
                    var flat = mproductcategories.FirstOrDefault(c => c.ProductCategoryCode == mcategorycodes[3]);
                    var consumo = mproductcategories.FirstOrDefault(c => c.ProductCategoryCode == mcategorycodes[4]);

                    var mappers = techdal.ArubaTechnorailContext.ImportOffers_GetMapping().ToList();
                    foreach (var map in mappers)
                    {
                        int? serviceCategoryId = null;
                        int? bandwidthCategoryId = null;

                        var serverCode = string.Format("OF-{0}-SRV", map.IDServer);

                        if (map.IdTipoArticoloServer > 2)
                        {
                            switch (map.IdTipoArticoloServer)
                            {
                                case 3:
                                    serviceCategoryId = dedicati != null ? (int?)dedicati.ProductCategoryID : null;
                                    bandwidthCategoryId = flat != null ? (int?)flat.ProductCategoryID : null;
                                    break;
                                case 4:
                                    serviceCategoryId = dedicati != null ? (int?)dedicati.ProductCategoryID : null;
                                    bandwidthCategoryId = consumo != null ? (int?)consumo.ProductCategoryID : null;
                                    break;
                                case 5:
                                    serviceCategoryId = managed != null ? (int?)managed.ProductCategoryID : null;
                                    bandwidthCategoryId = flat != null ? (int?)flat.ProductCategoryID : null;
                                    break;
                                case 6:
                                    serviceCategoryId = managed != null ? (int?)managed.ProductCategoryID : null;
                                    bandwidthCategoryId = consumo != null ? (int?)consumo.ProductCategoryID : null;
                                    break;
                                case 7:
                                    serviceCategoryId = webmatrix != null ? (int?)webmatrix.ProductCategoryID : null;
                                    bandwidthCategoryId = flat != null ? (int?)flat.ProductCategoryID : null;
                                    break;
                                case 8:
                                    serviceCategoryId = webmatrix != null ? (int?)webmatrix.ProductCategoryID : null;
                                    bandwidthCategoryId = consumo != null ? (int?)consumo.ProductCategoryID : null;
                                    break;
                            }

                            if (serviceCategoryId.HasValue && bandwidthCategoryId.HasValue)
                                arubadal.Context.ImportOffersInsertProductCorrelationMapping(1, map.IDArticolo, serverCode, serviceCategoryId, bandwidthCategoryId);
                        }
                        else
                        {
                            if (map.IdTipoArticoloServer == 1)
                            {
                                arubadal.Context.ImportOffersInsertProductSingleMapping(1, map.IDArticolo, serverCode);
                                arubadal.Context.ImportOffersInsertProductSingleMapping(3, map.IDArticolo, serverCode);
                            }                                
                            else if (map.IdTipoArticoloServer == 2)
                                arubadal.Context.ImportOffersInsertProductSingleMapping(4, map.IDArticolo, serverCode);
                        }
                    }

                    transaction.Commit();
                    Result = new ReadModel.ImportOffersOutput() { OperationResult = true };
                }
                catch (Exception e)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch { /*intentionally suppressed */}
                    Result = new ReadModel.ImportOffersOutput() { OperationResult = false };
                    throw new WorkflowOperationException(MessageCodesOffer.ERR_IMPORT_OFFERS_FAILED)
                    {
                        SystemException = e
                    };
                }
            }
        }
    }
}