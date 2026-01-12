using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Aruba.Workflow.Swite.Provisioning
{
    public class OPGetExpiredServices : OperationBase<SwiteUnprovisionParameters, List<SwiteExpiredDomainsResult>, NullWorkflowOperationValidator<SwiteUnprovisionParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }
        public OPGetExpiredServices(SwiteUnprovisionParameters parameter) : base(parameter) { }
        public override void Validate() { }
        public override void Reverse() { }
        public override void Run()
        {
            try
            {
                this.Result = new List<SwiteExpiredDomainsResult>();
                using (var context = new ArubaTechnorailDAL().ArubaTechnorailContext)
                {
                    var domains = context.USP_Swite_GetSwiteExpiredDomains();
                    bool toRevoke = false;
                    foreach (USP_Swite_GetSwiteExpiredDomainsResult item in domains)
                    {
                        if (item.Status != 10)
                        {
                            if (item.NomeDominio.ToLower().IndexOf(".eu") > -1)
                            {
                                if ((DateTime.Now.AddDays(-40) - item.DataScadenza).TotalDays >= 0)
                                    toRevoke = true;
                            }
                            else if (item.NomeDominio.ToLower().IndexOf(".es") > -1)
                            {
                                if ((DateTime.Now.AddDays(-10) - item.DataScadenza).TotalDays >= 0)
                                    toRevoke = true;
                            }
                            else
                            {
                                if ((DateTime.Now.AddDays(-30) - item.DataScadenza).TotalDays >= 0)
                                    toRevoke = true;
                            }
                        }
                        else
                            toRevoke = true; // Se è in stato 10 è comunque da deprovisionare

                        if (toRevoke)
                        {
                            this.Result.Add(new SwiteExpiredDomainsResult()
                            {
                                GUID = Guid.NewGuid().ToString(),
                                IdDominio = item.IdDominio,
                                NomeDominio = item.NomeDominio,
                                NomeDominioSwite  = item.NomeDominioSwite,
                                Status = item.Status,
                                DataScadenza = item.DataScadenza,
                                Login = item.Login
                            });
                        }
                    }
                }
                BulkLoadDomain();
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesSwite.ERR_LOAD_DOMAIN_SWITE_UNPROVISION_FAILED, ex);
            }
        }

        private void BulkLoadDomain()
        {
            // Take 10000 item each time and send it to database
            var total = this.Result.Count();
            var pageSize = 10000;
            var page = 1;
            bool canPage = true;
            while (canPage)
            {
                var skip = pageSize * (page - 1);
                canPage = skip < total;
                if (!canPage)
                    return;
                var list = this.Result.Select(t => t)
                        .Skip(skip)
                        .Take(pageSize)
                        .ToList();

                XElement xmlDocument = new XElement("Domains");
                DateTime RequestInsertOnUtc = DateTime.UtcNow;

                foreach (SwiteExpiredDomainsResult item in list)
                {
                    xmlDocument.Add(new XElement("Domain",
                        new XAttribute("Guid", item.GUID),
                        new XAttribute("DomainName", item.NomeDominio),
                        new XAttribute("DomainNameSwite", item.NomeDominioSwite),
                        new XAttribute("Login", item.Login),
                        new XAttribute("ExpireDate", item.DataScadenza),
                        new XAttribute("RequestInsertOnUtc", RequestInsertOnUtc)
                    ));
                }

                var delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
                delivery_ModelInterface.SwiteEnqueueExpiredDomains(xmlDocument.ToString());

                page++;
            }
        }
    }
}
