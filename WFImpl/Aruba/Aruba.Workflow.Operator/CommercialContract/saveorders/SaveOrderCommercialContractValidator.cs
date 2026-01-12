using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Operator.CommercialContract;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Operator
{
    public class SaveOrderCommercialContractValidator : WorkflowOperationValidatorBase<DTO.CommercialContractToProcess>
    {
        public override void Validate(DTO.CommercialContractToProcess contractToProcess)
        {
            var technorailReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            var technorailCustReadModelInterface = new TECHNO_CUST_ReadModelInterface(UserContext);
            var commercialContractHelpers = new CommercialContractHelpers();

            //Take version
            int? versionToTake = commercialContractHelpers.GetVersionOfContractForOrder(contractToProcess.ContractCode, contractToProcess.VersionId, contractToProcess.SavingType);

            //Take contract with right version
            var currentContract = technorailReadModelInterface.GetCommercialContractDetail(contractToProcess.ContractCode, versionToTake);

            if (currentContract == null)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACTCODE_NOTFOUND.AddPar(contractToProcess.ContractCode));
            }

            ReadModel.CommercialContractBasicInfo contractInfo = technorailReadModelInterface.GetCommercialContractBasicInfo(contractToProcess.ContractCode);
            if (contractInfo.HasPendingMigration)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.VLD_COMMCONTRACTS_COMMON_CONTRACTMIGRATIONPENDING);
            }

            if (!currentContract.DurationMonth.HasValue)
            {
                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACTCODE_HASNT_DURATION_OR_DATE.AddPar(contractToProcess.ContractCode));
            }

            //Check expired date
            if (currentContract.ContractDate.HasValue)
            {
                var expiredDate = commercialContractHelpers.GetContractExpirationDate(currentContract.ContractDate.Value, currentContract.DurationMonth.Value, currentContract.ServiceRenewMonthlyFrequency.Value,currentContract.IsFlexible, currentContract.ForcedActivationDate);
                if (DateTime.Now > expiredDate && (currentContract.IsAutoRenew!= null && (bool) !currentContract.IsAutoRenew))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_EXPIRED.AddPar(contractToProcess.ContractCode, expiredDate.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)));
                }
            }

            //Check if IsInvoicingDepartmentOK is given (only if not DummyContract)
            //if (!currentContract.IsDummyContract && !currentContract.IsInvoicingDepartmentOK)
            //{
            //    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_NOT_HAVE_INVOICINGOK.AddPar(contractToProcess.ContractCode));
            //}

            if (currentContract.IsDummyContract)
            {
                //Validations for Dummy Contract
                if (contractToProcess.SavingType != CommContractsRequestSavingType.FirstOrder)
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DUMMY_ONLY_FIRSTORDER.AddPar(contractToProcess.ContractCode));
                }
                else if (!string.IsNullOrWhiteSpace(currentContract.FirstMultiorderCreated))
                {
                    throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_DUMMY_HAVE_ORDERS_ALREADY.AddPar(contractToProcess.ContractCode));
                }
            }
            else
            {

                //If the contract have a pending upgrade to do, Get also the detail of last version
                ReadModel.CommercialContractDetail lastContract = null;

                //Switch by savingType requested
                if (contractToProcess.SavingType == CommContractsRequestSavingType.Upgrade)
                {
                    if (currentContract.HasPendingUpgrade.HasValue && currentContract.HasPendingUpgrade.Value)
                    {
                        if (currentContract.PrevCommContractsVersionID.HasValue)
                        {
                            lastContract = technorailReadModelInterface.GetCommercialContractDetail(contractToProcess.ContractCode, currentContract.PrevCommContractsVersionID);
                            if (lastContract == null)
                            {
                                throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_PREVIOUS_CONTRACT_NOTFOUND);
                            }
                        }
                        else
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_PREVIOUS_CONTRACT_NOTFOUND);
                        }
                    }
                    else
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_NOT_HAVE_PENDING_UPGRADE.AddPar(contractToProcess.ContractCode));
                    }
                }
                //else if (contractToProcess.SavingType == CommContractsRequestSavingType.Renew)
                //{
                //    var dayInAdvanceRenew = ConfigurationManager.AppSettings.Get("order.dayInAdvanceRenew").ToInt(0);
                //    if (DateTime.Now.AddDays(dayInAdvanceRenew) >= currentContract.NextRenewServiceDate)
                //    {
                //        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_ALREADY_RENEWED.AddPar(contractToProcess.ContractCode));
                //    }
                //}
                else if (contractToProcess.SavingType == CommContractsRequestSavingType.Renew || contractToProcess.SavingType == CommContractsRequestSavingType.ForcedRenew)
                {
                    int minDaysToMonthRenew = ConfigurationManager.AppSettings.Get("order.minDaysToMounthRenew").ToInt(15);
                    var duration = commercialContractHelpers.GetOrderDuration(currentContract, minDaysToMonthRenew);
                    if (duration <= 0)
                    {
                        //controllo se fatturazione parziale
                        var contract = technorailReadModelInterface.GetCommercialContract(currentContract.Id, versionToTake);
                        ReadModel.CommercialContractCalendarSpan ordersDuration = commercialContractHelpers.GetOrderDurationDay(contract);
                        if (ordersDuration.Days <= 0)
                        {
                            throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_RENEW_NOT_POSSIBLE_CONTRACT_EXPIRED.AddPar(contractToProcess.ContractCode));
                        }
                    }

                    IEnumerable<ReadModel.CommercialContractMultiOrderInfo> renewMultiOrders = technorailReadModelInterface.GetCommercialContractMultiOrders(currentContract.Id).MultiOrders.Where(multiOrder => multiOrder.RequestSavingTypeId.HasValue
                        && (multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.Renew || multiOrder.RequestSavingTypeId == ReadModel.Enums.CommContractsRequestSavingType.ForcedRenew));

                    // prevent generation of new renew order if contract has renew order unpaid (and therefore unevaded)
                    // if in such case renew order would be generated then it would cause problem with service expiration date progression between versions and with competenza dates in order items
                    if (renewMultiOrders.Any(multiOrder => !multiOrder.Canceled && !multiOrder.IsFullyEvaded))
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_RENEW_RENEWEVASIONPENDING.AddPar(contractToProcess.ContractCode));
                    }
                }
                else if (contractToProcess.SavingType == CommContractsRequestSavingType.FirstOrder)
                {
                    //Check if evasion is already made
                    if (currentContract.IsEvadedConfiguration)
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_VERSION_ALREADY_EVADED.AddPar(contractToProcess.ContractCode, contractToProcess.VersionId));
                    }

                    //If have yet order -> first order not possibile
                    if (currentContract.Services == null || !currentContract.Services.Any())
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_FIRSTORDER_NOT_POSSIBLE_SERVICES_NOTFOUND.AddPar(contractToProcess.ContractCode));
                    }
                    else if (currentContract.Services.Any(s => s.Orders != null && s.Orders.Any(o => !o.Cancelled)))
                    {
                        throw new WorkflowOperationException(MessageCodesCommercialContracts.ERR_COMMCONTRACTORDER_CONTRACT_FIRSTORDER_NOT_POSSIBLE_ORDERSFOUND.AddPar(contractToProcess.ContractCode));
                    }
                }
            }
        }
    }
}
