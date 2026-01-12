using System;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.ServiceReferences;
using System.Linq;
using Aruba.Business.ReadModel.Enums;
using System.Collections.Generic;
using Aruba.Business.ReadModel;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPChangeServicesActivationStatuses : OperationBase<int, WFChangeServicesActivationStatuses_Response, NullWorkflowOperationValidator<int>>
    {
        public override bool CanReverse { get { return true; } }

        public override bool CanRetry { get { return true; } }

        public OPChangeServicesActivationStatuses(int parameter) : base(parameter)
        {
        }

        private TECHNO_COMM_ModelInterface modelInterface;
        private ServiceManager serviceManager;

        public override void Run()
        {
            Result = new WFChangeServicesActivationStatuses_Response();

            var readModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            modelInterface = new TECHNO_COMM_ModelInterface(UserContext);
            serviceManager = new ServiceManager();

            try
            {
                Dictionary<int, IEnumerable<CommercialContractResourceToDisable>> resourcesToDisable = readModelInterface.GetCommercialContractResourcesToDisable()
                    .GroupBy(resource => resource.LoginId)
                    .ToDictionary(group => group.Key, group => group.Select(resourceToDisable => resourceToDisable));

                foreach (IEnumerable<CommercialContractResourceToDisable> resources in resourcesToDisable.Values)
                {
                    List<string> activeResourceCodes = null;

                    try
                    {
                        activeResourceCodes = GetActiveResourceCodes(resources.First().LoginId);
                    }
                    catch (Exception ex)
                    {
                        Result.ResourcesProcessed.AddRange(resources.Select(resource => new WFChangeServicesActivationStatuses_Response_ResourceProcessed
                        {
                            ResourceCode = resource.ResourceCode,
                            Success = false,
                            Error = ex.Message
                        }));
                    }

                    if (activeResourceCodes != null)
                    {
                        List<CommercialContractResourceToDisable> deactivatedResources = resources.Where(resource => !activeResourceCodes.Contains(resource.ResourceCode)).ToList();
                        foreach (CommercialContractResourceToDisable resource in deactivatedResources)
                        {
                            var processingResult = DisableResource(resource.ResourceCode);
                            Result.ResourcesProcessed.Add(processingResult);
                        }
                    }
                }

                modelInterface.UpdateCommercialContractsDeprovisioningStatus();

                if (Result.ResourcesProcessed.Any(resource => !resource.Success))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SERVICESACTIVATIONSTATUSESCHANGE_INCOMPLETE);
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTS_SERVICESACTIVATIONSTATUSESCHANGE_EXCEPTION, ex))
                {
                    SystemException = ex
                };
            }
        }

        private List<string> GetActiveResourceCodes(int loginId)
        {
            var cloudComputingService = serviceManager.GetCloudComputingService();

            ServiceReferences.CloudComputing.WebServiceResultOfListOfArticleResource cloudResult;
            try
            {
                cloudResult = cloudComputingService.GetActiveResources(loginId);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(string.Format("Error while getting active resources from CloudComputing: {0}", ExceptionHelper.GetMessage(ex)));
            }

            if (!cloudResult.Success || cloudResult.Value == null)
            {
                throw new InvalidOperationException(string.Format("Error in CloudComputing while getting active resources: {0}", cloudResult.ResultMessage));
            }

            return cloudResult.Value.Select(product => product.ResourceCode).ToList();
        }

        private WFChangeServicesActivationStatuses_Response_ResourceProcessed DisableResource(string resourceCode)
        {
            var result = new WFChangeServicesActivationStatuses_Response_ResourceProcessed
            {
                Success = true,
                ResourceCode = resourceCode
            };

            try
            {
                modelInterface.SaveCommercialContractResourceCodeStatus(resourceCode, CommercialContractServiceStatus.Disabled);
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Error = string.Format("Error while setting resource code as disabled: {0}", ExceptionHelper.GetMessage(ex));
            }

            return result;
        }

        public override void Reverse()
        {
        }
    }
}