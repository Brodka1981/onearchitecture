using System;
using System.Configuration;
using System.Linq;
using System.Collections.Generic;
using Aruba.MessageBrokerSystem.Entities;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;
using Aruba.Interfaces.Model;
using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
 
using System.Threading.Tasks.Dataflow;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Threading;
using System.Collections;

namespace Aruba.Workflow.Operator
{
    public class OPAutoSetCustomerServicesContractsOFACTS : OperationBase<DTO.AutoSetCustomerServicesContractsOFACTSRequest, ReadModel.AutoSetCustomerServicesContractsOFACTSResponse, NullWorkflowOperationValidator<DTO.AutoSetCustomerServicesContractsOFACTSRequest>>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPAutoSetCustomerServicesContractsOFACTS(DTO.AutoSetCustomerServicesContractsOFACTSRequest parameter) : base(parameter) { }

        GDPR_ModelInterface _gdprModelInterface;
        TECHNO_CUST_ReadModelInterface _technoCustReadModelInterface;        

        public override void Run()
        {
            try
            {
                _technoCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
                _gdprModelInterface = new GDPR_ModelInterface(UserContext);
                var gdprReadModelInterface = new GDPR_ReadModelInterface(UserContext);                

                var lstRequestConsensus = new List<GdprContractConsensusAutoAffini>();

                Result = new AutoSetCustomerServicesContractsOFACTSResponse();
                
                var customerWithActiveServicesIds = _technoCustReadModelInterface.GetCustomersWithActiveServices();
                Result.CustomersWithServiceFound = customerWithActiveServicesIds.Count;

                var contractConsensus = gdprReadModelInterface.GetContractConsensusAutoAffini(Parameter.ContractCode);
                Result.ContractConsensusFound = contractConsensus.Count;
                
                //Get Default Contract To Insert
                var defaultContractToInsert = gdprReadModelInterface.GetGdprLegalContracts(Parameter.ServiceCode, Parameter.DefaultLanguage, Parameter.ContractCode ).FirstOrDefault();

                if(defaultContractToInsert == null)
                {
                    throw new Exception(string.Format("Default Contract {0} in language {1} for service {2} not found", Parameter.ContractCode, Parameter.DefaultLanguage, Parameter.ServiceCode));
                }

                var hashSetCustomers = new HashSet<int>(customerWithActiveServicesIds);                
                var dictionaryConsensus = contractConsensus.ToLookup(item => item.ReferenceId);

                foreach (var customerWithActiveServicesId in hashSetCustomers)
                {                    
                    GdprContractConsensusAutoAffini customerContractConsensus = null;                    
                    customerContractConsensus = dictionaryConsensus[customerWithActiveServicesId].OrderByDescending(c=>c.ContractConsensusId).FirstOrDefault();

                    if (customerContractConsensus != null)
                    {                        
                        if (customerContractConsensus.Consensus == false && customerContractConsensus.IsAutoAffini)
                        {
                            //Put contract -> true    
                            customerContractConsensus.Consensus = true;
                            lstRequestConsensus.Add(customerContractConsensus);
                            Result.ContractConsensusUpdated++;
                        }
                    }
                    else
                    {
                        //Insert new Consensus -> true AutoAffini
                        var contractToInsert = new GdprContractConsensusAutoAffini()
                        {
                            ChannelId = (int)GdprContractsConsensusChannelType.All,
                            ContractId = defaultContractToInsert.ContractId,
                            IsAutoAffini = true,
                            ReferenceId = customerWithActiveServicesId,                            
                            Consensus = true
                        };

                        lstRequestConsensus.Add(contractToInsert);
                        Result.ContractConsensusInserted++;
                    }
                }

                foreach (var contractConsens in contractConsensus.Where(c => c.Consensus == true))
                {
                    if(!hashSetCustomers.Contains(contractConsens.ReferenceId))
                    {
                        //Put contract -> false
                        contractConsens.Consensus = false;
                        lstRequestConsensus.Add(contractConsens);
                        Result.ContractConsensusUpdated++;                        
                    }
                }

                if(lstRequestConsensus!= null && lstRequestConsensus.Any())
                {
                    var errors = StartAndWaitAddOrUpdateContractsBatch(lstRequestConsensus);
                    Result.Errors = errors;
                }
                
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesGDPR.ERR_GDPR_AUTOSET_OFACTS, e))
                {
                    SystemException = e
                };
            }
        }

        private List<AutoSetCustomerServicesContractsOFACTSError> StartAndWaitAddOrUpdateContractsBatch(List<GdprContractConsensusAutoAffini> requests)
        {            
            var maxDegreeOfParallelism = Parameter.MaxDegreeOfParallelism > 0 ? Parameter.MaxDegreeOfParallelism : 10;
            var errors = new ConcurrentBag<AutoSetCustomerServicesContractsOFACTSError>();

            var workerBlock = new ActionBlock<List<GdprContractConsensusAutoAffini>>(
               async (model) =>
               {                   
                   var results = await Task.Run(() => AddOrUpdateContractConsensus(model));
                   if (results != null)
                   {
                       foreach (var error in errors)
                       {
                           errors.Add(error);
                       }                       
                   }
               },
               new ExecutionDataflowBlockOptions
               {
                   MaxDegreeOfParallelism = maxDegreeOfParallelism
               });

            for (int i = 0; i < requests.Count; i += Parameter.NumInsertParallel)
            {
                workerBlock.Post(requests.GetRange(i, Math.Min(Parameter.NumInsertParallel, requests.Count - i)));
            }
            
            workerBlock.Complete();
            workerBlock.Completion.Wait(Timeout.Infinite, default(CancellationToken));
            return errors.ToList();
        }

        private List<AutoSetCustomerServicesContractsOFACTSError> AddOrUpdateContractConsensus(List<GdprContractConsensusAutoAffini> consensus)
        {
            var errors = new List<AutoSetCustomerServicesContractsOFACTSError>();
            foreach (var consent in consensus)
            {
                try
                {
                    var gdprModelInterface = new GDPR_ModelInterface(UserContext);
                    var request = new SetGDPRContractsConsensusRequest()
                    {
                        ReferenceId = consent.ReferenceId,
                        ReferenceType = GdprContractsConsensusReferenceType.CustomerId,
                        IPAddress = Parameter.MarkIPAddress,
                        Operator = Parameter.InsertOperatorSystemMarkCode,
                        ServiceCode = Parameter.ServiceCode,
                        Details = new List<GdprContractsConsensusDetail>()
                        {
                            new GdprContractsConsensusDetail()
                            {
                                ChannelType = (GdprContractsConsensusChannelType)consent.ChannelId,
                                ContractId = consent.ContractId,
                                Consensus = consent.Consensus
                            }
                        }
                    };

                    gdprModelInterface.SetGDPRContractsConsensus(request);
                }
                catch (Exception ex)
                {
                    errors.Add(new AutoSetCustomerServicesContractsOFACTSError()
                    {
                        ReferenceId = consent.ReferenceId,
                        Error = ex.Message
                    });
                }
            }
            
            return errors;
        }

        public override void Reverse()
        {
        }
    }

}