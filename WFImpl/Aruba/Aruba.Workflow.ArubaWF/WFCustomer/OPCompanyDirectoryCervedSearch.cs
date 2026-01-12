using Aruba.Business.DTO;
using Aruba.Interfaces.Helpers.CompanyDirectory;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.ArubaWF.WFCustomer
{
    public class OPCompanyDirectoryCervedSearch : OperationBase<DTO.CervedSearchRequest, ReadModel.Cerved.CompanyInfoCerved, NullWorkflowOperationValidator<DTO.CervedSearchRequest>>
    {
        public OPCompanyDirectoryCervedSearch(CervedSearchRequest parameter) : base(parameter) { }

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse() { throw new NotImplementedException(); }

        public override void Run()
        {
            var clientId = System.Configuration.ConfigurationManager.AppSettings["ClientId"];
            var clientSecret = System.Configuration.ConfigurationManager.AppSettings["ClientSecret"];
            var companyDirectoryBaseUrl = System.Configuration.ConfigurationManager.AppSettings["UrlBaseCerved"];

            var companyDirectoryInterface = new CompanyDirectoryInterface(companyDirectoryBaseUrl, clientId, clientSecret);
             
            Result = companyDirectoryInterface.CompanyDirectoryCervedSearch(Parameter);
        }

    }
}
