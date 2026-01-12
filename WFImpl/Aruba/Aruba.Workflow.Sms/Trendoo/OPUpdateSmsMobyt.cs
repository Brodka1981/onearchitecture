using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using RS;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Sms
{
    public class OPUpdateSmsMobyt : OperationBase<DTO.SmsMobytUpdateSubAccount, ReadModel.SmsMobytUpdateSubAccountResponse, NullWorkflowOperationValidator<DTO.SmsMobytUpdateSubAccount>>
    {
        private readonly string _trendooHostRest = ConfigurationManager.AppSettings["Trendoo_Host"];
        private readonly string _trendooAdminUserName = ConfigurationManager.AppSettings["Trendoo_Username"];
        private readonly string _trendooAdminPassword = ConfigurationManager.AppSettings["Trendoo_Password"];        

        public OPUpdateSmsMobyt(DTO.SmsMobytUpdateSubAccount parameter) : base(parameter) { }

        public override void Run()
        {
            int dbUpdatesPageSize = 200;
            var technoReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
            ReadModel.SmsMobytUpdateSubAccountResponse response = new ReadModel.SmsMobytUpdateSubAccountResponse();

            List<ReadModel.SmsTrendooProfile> trendooProfiles = new List<ReadModel.SmsTrendooProfile>();

            try
            {
               trendooProfiles = technoReadModelInterface.GetTrendooProfilesWithoutIDSubAccount();
            }
             catch(Exception ex)
            {
                response.HasError = true;
                response.Errors.Add(string.Format("Error calling USP GetTrendooProfilesWithoutIDSubAccount. Exception: {0}", ex.Message));
            }
                

            if (trendooProfiles.Count > 0)
            {
                ISmsRestConnection trendooService = ServiceManager.GetTrendooRestClient(_trendooHostRest, _trendooAdminUserName, _trendooAdminPassword);
                GetSubaccountsResponse trendooResponse = trendooService.GetSubaccounts();

                if (trendooResponse.TrendooSubaccounts.Count > 0)
                {
                    //now I paginate the calls to the stored procedures to update the table SmsMobyt with the IDSubaccount
                    int callsNeeded = (int)Math.Ceiling(trendooProfiles.Count / (decimal)dbUpdatesPageSize);

                    for (int i = 0; i < callsNeeded; i++)
                    {
                        string UsernameMobytIDSubaccount = "";
                        foreach (var profile in trendooProfiles.Skip(i * dbUpdatesPageSize).Take(dbUpdatesPageSize))
                        {
                            if (trendooResponse.TrendooSubaccounts.ContainsKey(profile.ProfileName))
                            {
                                int idSubaccount = trendooResponse.TrendooSubaccounts[profile.ProfileName];
                                UsernameMobytIDSubaccount = string.Concat(UsernameMobytIDSubaccount, string.Format("{0}.{1};", profile.IDSmsMobyt, idSubaccount));
                            }
                        }

                        try
                        {
                            var transactionResult = technoReadModelInterface.UpdateSmsMobytIDSubAccount(UsernameMobytIDSubaccount);
                            if (transactionResult.ReturnValue == -1)
                            {
                                response.HasError = true;
                                response.Errors.Add(string.Format("Error calling UpdateSmsMobytIDSubAccount. Calls to DB {0}/{1}. Error: {2}", i + 1, callsNeeded, transactionResult.DescErrore));
                            }
                            else
                            {
                                response.AccountsUpdated += transactionResult.ReturnValue;
                            }
                        }
                        catch (Exception ex)
                        {
                            response.HasError = true;
                            response.Errors.Add(string.Format("Exception calling UpdateSmsMobytIDSubAccount. Calls to DB {0}/{1}. Error: {2}", i + 1, callsNeeded, ex.Message));
                        }
                    }
                }
            }

            Result = response;
        }

        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return true; } }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
