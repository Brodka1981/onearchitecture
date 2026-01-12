using System.Collections.Generic;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.WebApi.Common.Controllers.Base;
using Aruba.Workflow.WebApi.Entities;
using ReadModel = Aruba.Business.ReadModel;
using System;
using System.Linq;
using System.Web.Http;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel.Enums;
using System.Configuration;
using Aruba.Technorail.DAL;
using Aruba.Business.ReadModel;
using Aruba.WebApi.Cloud.Controllers.Order;

namespace Aruba.WebApi.Cloud.Controllers.CloudStart
{
    public class CloudStartController : ApiControllerBase
    {      


        [HttpPost]
        public ApiResponse<ReadModel.CloudStartPrice> GetCloudStartInfo([FromBody] List<BaseCatalogProduct> cloudStartRequest)
        {
            var technoReadModel = new TECHNO_COMM_ReadModelInterface(UserContext);
            var commSysReadModel = new COMM_ReadModelInterface(UserContext);
            ApiResponse<ReadModel.CloudStartPrice> response = new ApiResponse<ReadModel.CloudStartPrice>()
            {
                Success = true,
                Body = new ReadModel.CloudStartPrice(),
            };

            Get_CloudArticoliCreditoExtra_ByID_Result articoloWithPrice = new Get_CloudArticoliCreditoExtra_ByID_Result();
            
            string productcodeCloudStart = string.Empty;
            if (isLoggedUserACompany())
                productcodeCloudStart = ConfigurationManager.AppSettings[OrderHelper.CLOUDSTART_PRODUCTCODE_COMPANY];
            else
                productcodeCloudStart = ConfigurationManager.AppSettings[OrderHelper.CLOUDSTART_PRODUCTCODE_USER];

            var productId = cloudStartRequest.FirstOrDefault(x => x.ProductCode == productcodeCloudStart)?
                                                .ProductPricings.FirstOrDefault()?
                                                .PriceListElementID.ToString();
            if(productId != null)
            {
                int? idArticolo = commSysReadModel.Get_TechnorailID_Articoli(productId);
                if (idArticolo != null)
                    articoloWithPrice = technoReadModel.Get_CloudArticoliCreditoExtra_ByID(idArticolo.ToString());
                else
                    response.Success = false;


                if (articoloWithPrice != null)
                {
                    response.Body.Costo = articoloWithPrice.Costo.Value;
                    response.Body.CreditoExtra = articoloWithPrice.CreditoExtra.Value;
                    response.Body.DescrizioneArt = articoloWithPrice.DescrizioneArt;
                    response.Body.DescrizioneFullArt = articoloWithPrice.DescrizioneFullArt;
                }
                else
                    response.Success = false;
            }
            else
                response.Success= false;

            return response;
        }

        private bool isLoggedUserACompany()
        {
            var customerReadInterface = new CUST_ReadModelInterface(UserContext);
            var anagraficaUser = customerReadInterface.GetAnagraficaByIDAnagrafica(UserContext.IDAnagraficaTechnorail.Value);
            bool loggedUserIsACompany = false;
            if (anagraficaUser.FlagAzPr.HasValue)
            {
                loggedUserIsACompany = anagraficaUser.FlagAzPr.Value;
            }

            return loggedUserIsACompany;
        }
    }
}