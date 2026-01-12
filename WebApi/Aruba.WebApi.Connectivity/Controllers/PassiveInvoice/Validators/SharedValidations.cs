using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using DTOEnums = Aruba.Business.DTO.Enums;
using ReadModel = Aruba.Business.ReadModel;
using ReadModelEnums = Aruba.Business.ReadModel.Enums;

namespace Aruba.WebApi.Connectivity.Controllers.PassiveInvoice.Validators
{
    public class SharedValidations
    {
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public SharedValidations(DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
        }

        public void ValidateTemplateEntryMatchCriterias(ReadModelEnums.PassiveInvoiceProvider provider, DTOEnums.PassiveInvoiceEntryType entryType, List<int> matchCriterias)
        {
            if (matchCriterias == null || matchCriterias.Count == 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIASNOTSPECIFIED);
            }

            if (matchCriterias.Count != matchCriterias.Distinct().Count()) // Duplicated
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIASNOTVALID);
            }

            var allMatchCriterias = new List<ReadModel.PassiveInvoiceGetMatchCriteria>();
            foreach (var matchCriteriaId in matchCriterias)
            {
                if (matchCriteriaId <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIAIDNOTSPECIFIED);
                }

                var matchCriteria = deliveryReadModelInterface.PassiveInvoiceGetMatchCriteria(matchCriteriaId);
                if (matchCriteria == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIANOTEXIST.AddPar(matchCriteriaId));
                }

                if (matchCriteria.PassiveInvoiceProviderId != provider)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_MATCHCRITERIA_PROVIDERIDMISMATCH.AddPar(matchCriteriaId));
                }

                if ((DTOEnums.PassiveInvoiceEntryType)matchCriteria.PassiveInvoiceEntryTypeId != entryType)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_MATCHCRITERIA_ENTRYTYPEIDMISMATCH.AddPar(matchCriteriaId));
                }

                allMatchCriterias.Add(matchCriteria);
            }

            // Same Name
            if (allMatchCriterias.GroupBy(x => x.Name).Any(x => x.Count() > 1))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIASSIMILARNOTVALID);
            }
        }

        public void ValidateTemplateEntryCheckCriterias(ReadModelEnums.PassiveInvoiceProvider provider, List<DTO.PassiveInvoiceTemplateEntryCheckCriteria> checkCriterias)
        {
            if (checkCriterias.Count != checkCriterias.Distinct().Count()) // Duplicated CheckCriteria
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_MATCHCRITERIAIDISNOTVALID);
            }

            var allowedCheckCriteriaParameters = deliveryReadModelInterface.PassiveInvoiceGetCheckCriteriaParameters(passiveInvoiceProviderId: provider);
            var allowedCheckCriterias = deliveryReadModelInterface.PassiveInvoiceGetCheckCriterias();
            foreach (var checkCriteria in checkCriterias)
            {
                if (checkCriteria.CheckCriteriaId <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERIDNOTVALID);
                }

                if (allowedCheckCriterias.FirstOrDefault(cc => cc.PassiveInvoiceCheckCriteriaId == checkCriteria.CheckCriteriaId).IsImplicit)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERISIMPLICIT);
                }

                var parametersKey = checkCriteria.Parameters.GroupBy(ccp => ccp.ParameterId).Select(ccp => ccp.Key);
                if (parametersKey.Count() != parametersKey.Distinct().Count()) // Duplicated CheckCriteriaParameter
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERIDISNOTVALID);
                }

                if (parametersKey.Count() != allowedCheckCriteriaParameters.Where(allowed => allowed.PassiveInvoiceCheckCriteriaId == checkCriteria.CheckCriteriaId).Select(allowed => allowed.PassiveInvoiceCheckCriteriaParameterId).Count())
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERIDISMOREORLESSTHANPOSSIBLE);
                }

                foreach (var parameter in checkCriteria.Parameters)
                {
                    if (parameter.ParameterId <= 0)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERIDNOTSPECIFIED);
                    }

                    if (!allowedCheckCriteriaParameters.Any(allowed => allowed.PassiveInvoiceCheckCriteriaParameterId == parameter.ParameterId))
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAIDNOTSPECIFIED);
                    }

                    var checkCriteriaParameterDb = allowedCheckCriteriaParameters.FirstOrDefault(allowed => allowed.PassiveInvoiceCheckCriteriaParameterId == parameter.ParameterId);
                    if (checkCriteriaParameterDb.Kind != null && checkCriteriaParameterDb.Kind.Value == ReadModelEnums.PassiveInvoiceCheckCriteriasParameterKind.Dropdown && parameter.Values.Count > 1)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERVALUEIDNOTVALIDFORTHISCHECKCRITERIAPARAMETERID);
                    }

                    if (parameter.Values.Count != parameter.Values.Distinct().Count()) // Duplicated CheckCriteriaParameterValue
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERVALUEIDISNOTVALID);
                    }

                    var allowedParameterValues = deliveryReadModelInterface.PassiveInvoiceGetCheckCriteriaParameterValues(passiveInvoiceCheckCriteriaParameterId: parameter.ParameterId);
                    if (allowedParameterValues.Any() && !parameter.Values.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERVALUEMISSING);
                    }

                    if (!allowedParameterValues.Any() && parameter.Values.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERVALUENOTEXPECTED);
                    }

                    foreach (var value in parameter.Values)
                    {
                        if (value <= 0)
                        {
                            throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERVALUEIDNOTSPECIFIED);
                        }

                        if (!allowedParameterValues.Any(allowed => allowed.PassiveInvoiceCheckCriteriaParameterId == parameter.ParameterId && allowed.PassiveInvoiceCheckCriteriaParameterValueId == value))
                        {
                            throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAPARAMETERVALUEIDNOTVALID);
                        }
                    }
                }
            }
        }

        public void ValidateTemplateEntryReconciliationExclusions(List<int> reconciliationExclusions)
        {
            var allowedExlusions = deliveryReadModelInterface.PassiveInvoiceGetReconciliationExclusions();
            foreach (int exclusionId in reconciliationExclusions)
            {
                if (exclusionId <= 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_EXCLUSIONIDNOTVALID);
                }

                if (!allowedExlusions.Any(allowed => allowed.PassiveInvoiceReconciliationExclusionId == exclusionId))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TEMPLATE_ENTRY_RECONCILIATIONEXCLUSIONMATCH);
                }
            }
        }

        public void ValidateProvider(DTOEnums.PassiveInvoiceProvider provider)
        {
            if (!Enum.IsDefined(typeof(DTOEnums.PassiveInvoiceProvider), provider))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PROVIDERIDNOTVALID);
            }
        }

        public void ValidateEntryType(DTOEnums.PassiveInvoiceEntryType entryType)
        {
            if (!Enum.IsDefined(typeof(DTOEnums.PassiveInvoiceEntryType), entryType))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYTYPEIDNOTVALID);
            }
        }

        public void ValidateEntryMode(DTOEnums.PassiveInvoiceEntryMode entryMode)
        {
            if (!Enum.IsDefined(typeof(DTOEnums.PassiveInvoiceEntryMode), entryMode))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_ENTRYMODEIDNOTVALID);
            }
        }

        public void ValidateOperatorName(string operatorName)
        {
            if (string.IsNullOrEmpty(operatorName))
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_OPERATORNOTSPECIFIED);
            }
        }

        public void ValidatePriority(int priority)
        {
            if (priority <= 0)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_PRIORITYNOTSPECIFIED);
            }
        }
    }
}
