using Aruba.Business.DTO.SslCertificate;
using Aruba.Interfaces.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Aruba.Workflow.ArubaWF.Delivery.WFSslCertificate
{
    public abstract class OPSslCertificateBase<Tin, Tout, Tvalidator> : OperationBase<Tin, Tout, Tvalidator>
          where Tvalidator : WorkflowOperationValidatorBase<Tin>, new()
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface delivery_ModelInterface;

        public OPSslCertificateBase(Tin parameter)
            : base(parameter)
        {
            this.delivery_ModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        protected void SetServiceDeliveryStatus(int serviceID, Exception exception)
        {
            var deliveryMessage = GetServiceDeliveryMessage(exception);

            this.delivery_ModelInterface.SetServiceDeliveryStatus(new ServiceDeliveryStatusSetting
            {
                ServiceID = serviceID,
                DeliveryStatus = (this.CurrentAttemp == this.MaxAttemps ? Business.DTO.Enums.ServiceDeliveryStatus.Error : Business.DTO.Enums.ServiceDeliveryStatus.Warning),
                DeliveryMessage = deliveryMessage
            });
        }

        private string GetServiceDeliveryMessage(Exception exception)
        {
            var exceptions = new List<Exception>();

            var aggregateException = exception as AggregateException;
            if (aggregateException != null)
            {
                exceptions.AddRange(aggregateException.Flatten().InnerExceptions);
            }
            else
            {
                exceptions.Add(exception);
            }

            var deliveryMessage = new StringBuilder();
            deliveryMessage.AppendFormat("Current operation: {0}. Attempt: {1}. MessageID: {2}",
                ((System.Reflection.MemberInfo)(this.GetType())).Name,
                this.CurrentAttemp, base.ParentWorkflow?.Message?.MessageId);

            if (exceptions.Any())
            {
                deliveryMessage.AppendLine();
                deliveryMessage.AppendLine();
                foreach (var exc in exceptions)
                {
                    deliveryMessage.AppendLine(exc.ToString());
                }
            }
            return deliveryMessage.ToString();
        }
    }
}
