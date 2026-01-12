using Aruba.Business.DTO;
using Aruba.Business.ReadModel;
using Aruba.Business.ReadModel.Enums;
using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Diagnostics;
using System.Linq;

namespace Aruba.Workflow.Office365.Management
{
    public class OPChangeOffice365Status : OperationBase<ChangeOffice365Status, ChangeOffice365StatusResult, NullWorkflowOperationValidator<ChangeOffice365Status>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface delivery_ModelInterface;
        private readonly DELIVERY_ReadModelInterface delivery_ReadModelInterface;
        private readonly TECHNO_COMM_ReadModelInterface technoCommReadModelInterface;
        private readonly TECHNO_SERV_ReadModelInterface techno_Serv_ModelInterface;

        private GetOffice365ServiceByServiceIDResult service;

        public OPChangeOffice365Status(ChangeOffice365Status parameter)
            : base(parameter)
        {
            this.delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
            this.delivery_ReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.technoCommReadModelInterface = new TECHNO_COMM_ReadModelInterface(UserContext);
            this.techno_Serv_ModelInterface = new TECHNO_SERV_ReadModelInterface(UserContext);
        }

        private enum OperationType
        {
            Nothing, Activating, Activation, Upgrade, Suspension, Reactivation, Deletion, Deactivation, InApproval
        }

        public override void Run()
        {
            try
            {
                service = delivery_ReadModelInterface.GetOffice365ServiceByServiceID(this.Parameter.ServiceID);

                BeginTransaction();

                var operationPerformed = ChangeDeliveryStatus();
                
                if (operationPerformed != OperationType.Nothing)
                {
                    if (operationPerformed != OperationType.Activating && operationPerformed != OperationType.InApproval)
                    {
                        SetOffice365OrderProcessed(service.OrderID);
                    }

                    var serviceNote = string.Format("Cambio stato da {0} a {1}", (ServiceStatuses)service.ServiceStatusID, (ServiceStatuses)this.Parameter.ServiceStatusID);
                    delivery_ModelInterface.InsertServiceNote(this.Parameter.ServiceID, serviceNote, this.Parameter.Operator);
                }

                CommitTransaction();

                SendActivationEmail(operationPerformed);

                this.Result = new ChangeOffice365StatusResult();
            }
            catch
            {
                SafeRollback();
                throw;
            }
        }

        private OperationType ChangeDeliveryStatus()
        {
            var result = OperationType.Nothing;

            try
            {
                var currentServiceStatus = (ServiceStatuses)service.ServiceStatusID;
                var nextServiceStatus = (ServiceStatuses)this.Parameter.ServiceStatusID;

                if (currentServiceStatus == nextServiceStatus)
                {
                    result = OperationType.Nothing;
                    return result;
                }

                GrantServiceProcessing();

                if (nextServiceStatus == ServiceStatuses.Active && (
                        currentServiceStatus == ServiceStatuses.Activating ||
                        currentServiceStatus == ServiceStatuses.Created ||
                        currentServiceStatus == ServiceStatuses.ToBeActivated ||
                        currentServiceStatus == ServiceStatuses.ActivatingError
                    ))
                {
                    ActivateO365Service();
                    result = OperationType.Activation;
                }
                else if (nextServiceStatus == ServiceStatuses.Suspended)
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, DateTime.UtcNow, null);
                    result = OperationType.Suspension;
                }
                else if (nextServiceStatus == ServiceStatuses.Active && currentServiceStatus == ServiceStatuses.ToBeUpgraded)
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, null, null);
                    result = OperationType.Upgrade;
                }
                else if (nextServiceStatus == ServiceStatuses.ToBeActivated && (currentServiceStatus == ServiceStatuses.Deactivated || currentServiceStatus == ServiceStatuses.Suspended))
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, null, null);
                    result = OperationType.Reactivation;
                }
                else if (nextServiceStatus == ServiceStatuses.Deleted)
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, null, null);
                    result = OperationType.Deletion;
                }
                else if (nextServiceStatus == ServiceStatuses.Deactivated || nextServiceStatus == ServiceStatuses.Deactivating)
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, null, null);
                    result = OperationType.Deactivation;
                }
                else if (nextServiceStatus == ServiceStatuses.ToBeUpgraded)
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, null, null);
                    result = OperationType.Upgrade;
                }
                else if (nextServiceStatus == ServiceStatuses.Created
                    || nextServiceStatus == ServiceStatuses.Activating
                    || nextServiceStatus == ServiceStatuses.ActivatingError
                    || nextServiceStatus == ServiceStatuses.ToBeActivated)
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, null, null);
                    result = OperationType.Activating;
                } else if (nextServiceStatus == ServiceStatuses.InApproval) 
                {
                    delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, null, null, null, null, null, null, null);
                    result = OperationType.InApproval;
                }

                base.SetObjectState<Office365StatusTransiction>(new Office365StatusTransiction()
                {
                    PreviousState = currentServiceStatus,
                    CurrentState = nextServiceStatus
                });
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CHANGE_OFFICE365_SERVICE_STATUS_FAILED)
                {
                    SystemException = e
                };
            }

            return result;
        }

        private void GrantServiceProcessing()
        {
            var processingInfo = delivery_ReadModelInterface.GetOffice365ProcessingInfoByServiceID(this.Parameter.ServiceID);
            var grantProcessing = (processingInfo == null ||
                                   processingInfo.InProcessing.HasValue &&
                                   processingInfo.InProcessing.Value == false);
            if (!grantProcessing)
            {
                var message = "";
                if (!processingInfo.InProcessing.HasValue)
                {
                    message = string.Format("Service ID {0} cannot be processed", this.Parameter.ServiceID);
                }
                else if (processingInfo.InProcessing.Value)
                {
                    message = string.Format("Service ID {0} is already being processed", this.Parameter.ServiceID);
                }

                throw new WorkflowOperationException(MessageCodesOffice365.ERR_CHANGE_OFFICE365_SERVICE_STATUS_FAILED.AddPar(message));
            }
        }

        public override void Reverse()
        {

        }

        private void ActivateO365Service()
        {
            var expiredDate = DateTime.UtcNow.AddMonths(service.Duration);
            var now = DateTime.UtcNow;
            delivery_ModelInterface.ChangeOffice365Status(this.Parameter.ServiceID, this.Parameter.ServiceStatusID, null, expiredDate, now, null, now, UserContext.UserName, null, Parameter.MicrosoftUsername);
        }

        private void SetOffice365OrderProcessed(int? orderId)
        {
            if (!orderId.HasValue)
                return;

            try
            {
                var order = technoCommReadModelInterface.GetDeliveryServiceOrder(orderId.Value);
                var renewalDuration = order.Lines.Where(l => l.IsRenewal).Select(l => l.Duration).FirstOrDefault();

                var now = DateTime.Now;
                DateTime expirationDate;

                foreach (var item in order.Lines.OrderBy(l => l.IsRenewal))
                {
                    if (item.ItemId.HasValue)
                    {
                        if (item.IsUpgradeOrDowngrade)
                        {
                            //Upgrade:          expirationDate => ExpiresOnUtc - durata
                            expirationDate = service.ExpiresOnUtc.Value;
                        }
                        else if (item.IsRenewal)
                        {
                            //Rinnovo:          expirationDate => ExpiresOnUtc + durata
                            expirationDate = service.ExpiresOnUtc.Value.AddMonths(renewalDuration);
                        }
                        else
                        {
                            //1a Attivazione:   expirationDate => now + durata (la durata del rinnovo è 0)
                            expirationDate = now.AddMonths(service.Duration);
                        }                        

                        techno_Serv_ModelInterface.SetOffice365OrderAsProcessed(item.UniqueItemId, expirationDate);
                    }
                }

                delivery_ModelInterface.MarkServiceOrderAsProcessed(this.Parameter.ServiceID, orderId.Value);
            }
            catch (Exception e)
            {
                throw new WorkflowOperationException(MessageCodesOffice365.ERR_OFFICE365_PROCESS_ORDER_FAILED)
                {
                    SystemException = e
                };
            }
        }

        private void SendActivationEmail(OperationType operationPerformed)
        {
            switch (operationPerformed)
            {
                case OperationType.Activation:
                    if (!string.IsNullOrWhiteSpace(this.Parameter.Office365Username))
                    {
                        var sendEmailRequest = new SendActivationOffice365EmailInfo()
                        {
                            Username = this.Parameter.Office365Username,
                            Password = this.Parameter.Office365Password,
                            ServiceID = this.Parameter.ServiceID,
                        };

                        base.ExecuteWorkflow("Aruba.Workflow.Office365", "Aruba.Workflow.Office365.Schedulers.WFSendActivationOffice365Email", sendEmailRequest, true);
                    }
                    break;
                case OperationType.Upgrade:
                case OperationType.Suspension:
                case OperationType.Reactivation:
                case OperationType.Deletion:
                case OperationType.Activating:
                case OperationType.Nothing:
                default:
                    break;
            }
            
        }

        #region Transactions
        private void CommitTransaction()
        {
            techno_Serv_ModelInterface.CommitTransaction();
            Trace.WriteLine("COMMIT TRANSACTION issued to Technorail DB");

            delivery_ModelInterface.CommitTransaction();
            Trace.WriteLine("COMMIT TRANSACTION issued to ArubaDelivery DB");
        }

        private void BeginTransaction()
        {
            delivery_ModelInterface.BeginTransaction();
            Trace.WriteLine("BEGIN TRANSACTION issued to ArubaDelivery DB");

            techno_Serv_ModelInterface.BeginTransaction();
            Trace.WriteLine("BEGIN TRANSACTION issued to Technorail DB");
        }

        private void SafeRollback()
        {
            try
            {
                techno_Serv_ModelInterface.RollbackTransaction();
                Trace.WriteLine("ROLLBACK TRANSACTION issued to Technorail DB.");
            }
            catch (Exception rollbackEx)
            {
                Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to Technorail DB: {0}".FormatEx(
                    rollbackEx.ToString()));
            }

            try
            {
                delivery_ModelInterface.RollbackTransaction();
                Trace.WriteLine("ROLLBACK TRANSACTION issued to ArubaDelivery DB.");
            }
            catch (Exception rollbackEx)
            {
                Trace.TraceError("Unable to issue ROLLBACK TRANSACTION to ArubaDelivery DB: {0}".FormatEx(
                    rollbackEx.ToString()));
            }
        }
        #endregion Transactions
    }

    public class Office365StatusTransiction
    {
        public ServiceStatuses PreviousState { get; set; }
        public ServiceStatuses CurrentState { get; set; }
    }

}
