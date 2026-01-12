using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Technorail.DAL;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.Interfaces.ReadModel;
using Aruba.Business.ReadModel;
using Aruba.Business.DTO.Enums;
using RMEnums = Aruba.Business.ReadModel.Enums;
using System.Transactions;
using Aruba.Workflow.Operator.CommercialContract;

namespace Aruba.Workflow.Operator
{
    public class OPCancelMultiorderCommercialContracts : OperationBase<DTO.MultiorderCommercialContracts, bool, CancelMultiorderCommercialContractsValidator>
    {

        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return true; } }

        public OPCancelMultiorderCommercialContracts(DTO.MultiorderCommercialContracts parameter) : base(parameter) { }

        public override void Run()
        {
            try
            {
                using (var transation = new TransactionScope())
                {
                    Result = false;
                    var technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
                    var technoServReadModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
                    var tecnoCommModelInterface = new TECHNO_COMM_ModelInterface(UserContext);

                    //Take info
                    var multiorderInfo = technoCommReadModelInterface.GetCommercialContractMultiorderDetail(Parameter.MultiorderId);
                    var contractDetail = technoCommReadModelInterface.GetCommercialContractDetail(multiorderInfo.ContractCode, multiorderInfo.VersionId);

                    //Pick
                    if (tecnoCommModelInterface.PickCommercialContract(multiorderInfo.ContractCode))
                    {

                        try
                        {
                            //-----------------------------------------------------------------------------------------------
                            //--------------------------------Common Operations----------------------------------------------
                            //-----------------------------------------------------------------------------------------------

                            //Cancel all Orders
                            foreach (var orderId in multiorderInfo.Orders)
                            {
                                var response = technoServReadModelInterface.CancelOrderOperator(orderId);
                            }

                            //Cancel Multiorder of CommercialContract
                            tecnoCommModelInterface.SetCommercialContractMultiorderCancelled(Parameter.MultiorderId, true);

                            //Clear new (not present in RisorseEsterne) resources
                            tecnoCommModelInterface.ClearCommercialContractMultiorderNewResources(Parameter.MultiorderId);

                            //Set evasion Status to null
                            tecnoCommModelInterface.SetCommercialContractEvasionStatus(multiorderInfo.ContractCode, multiorderInfo.VersionId, null);

                            //Set invoicing state
                            tecnoCommModelInterface.SetCommercialContractInvoicingDepartmentState(multiorderInfo.ContractId, multiorderInfo.VersionId, false, UserContext.UserName);

                            //-----------------------------------------------------------------------------------------------
                            //--------------------------------Conditional Operations-----------------------------------------
                            //-----------------------------------------------------------------------------------------------

                            //FirstOrder
                            if (multiorderInfo.RequestSavingType == RMEnums.CommContractsRequestSavingType.FirstOrder)
                            {
                                //Set to null the NextRenewServiceDate
                                tecnoCommModelInterface.UpdateCommercialContractNextRenewServiceDate(multiorderInfo.ContractCode, null);

                                //Remove all assigned service
                                //foreach (var serviceId in GetAllAssignedServiceIDs(contractDetail))
                                //{
                                //    tecnoCommModelInterface.DeleteCommercialContractAssignedService(multiorderInfo.ContractCode, multiorderInfo.VersionId, serviceId);
                                //}

                            }
                            //Upgrade
                            else if (multiorderInfo.RequestSavingType == RMEnums.CommContractsRequestSavingType.Upgrade)
                            {
                                var prevContractDetail = technoCommReadModelInterface.GetCommercialContractDetail(multiorderInfo.ContractCode, multiorderInfo.VersionId - 1);

                                //Make difference and delete assigned services created with this version
                                var serviceIds = GetAllAssignedServiceIDs(contractDetail);
                                var prevServiceIds = GetAllAssignedServiceIDs(prevContractDetail);

                                //foreach (var serviceId in serviceIds.Except(prevServiceIds))
                                //{
                                //    tecnoCommModelInterface.DeleteCommercialContractAssignedService(multiorderInfo.ContractCode, multiorderInfo.VersionId, serviceId);
                                //}

                                //Upgrade IsUpgradeProcessed
                                tecnoCommModelInterface.SetCommercialContractHasPendingUpgrade(multiorderInfo.ContractCode, multiorderInfo.VersionId, true);

                            }

                            //Unpick
                            tecnoCommModelInterface.UnpickCommercialContract(multiorderInfo.ContractCode);
                            transation.Complete();

                            Result = true;

                        }
                        catch(Exception ex){

                            if (multiorderInfo != null && string.IsNullOrWhiteSpace(multiorderInfo.ContractCode))
                            {
                                //Unpick
                                tecnoCommModelInterface.UnpickCommercialContract(multiorderInfo.ContractCode);
                            }
                            throw ex;
                        }
                    }
                }
            }
            catch (WorkflowOperationException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(ExceptionHelper.FormatMessageCode(MessageCodesCommercialContracts.ERR_COMMCONTRACTCANCELMULTIORDER, e))
                {
                    SystemException = e
                };
            }


        }

        private List<int> GetAllAssignedServiceIDs(CommercialContractDetail contractDetail)
        {
            List<int> serviceIds = new List<int>();

            foreach (var service in contractDetail.Services)
            {
                foreach (var assignedService in service.ServicesAssigned)
                {
                    serviceIds.Add(assignedService.ServiceID);
                }
            }

            return serviceIds;
        }

        public override void Reverse()
        {

        }

    }
}
