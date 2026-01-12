using System;
using System.Configuration;
using Aruba.Business.Entities.Mapping.Customer;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences.AnagraficaService;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.ServiceReferences;
using Aruba.Workflow.WebApi.Entities;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.ArubaWF.WFBrand
{
    public class OPUpdateBrandPriceList : OperationBase<DTO.BrandPriceList, bool, UpdateBrandPriceListValidator>
    {

        private COMM_ModelInterface modelInterface;

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPUpdateBrandPriceList(DTO.BrandPriceList parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                modelInterface = new COMM_ModelInterface(UserContext);

                Result = modelInterface.UpdateBrandPriceList(Parameter.BrandCode, Parameter.PriceListCode, ContextUserName);
            }
            catch (WorkflowOperationException wex)
            {
                throw wex;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesBrand.ERR_BRAND_UPDATEPRICELIST_FAILED)
                {
                    SystemException = e
                };
            }
        }

        public override void Reverse()
        {
            //if (Result != null)
            //{

            //}
            if (!Result)
            {

            }
        }
    }
}
