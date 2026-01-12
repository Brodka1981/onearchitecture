using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Aruba.Business.DTO.Enums;
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Business.ReadModel;
using System.Linq;

namespace Aruba.Workflow.ESecurity
{
    public sealed class ServiceOrdersToProcessEnumerator :
        IEnumerable<ServiceOrderToProcessTuple>, IEnumerator<ServiceOrderToProcessTuple>
    {
        readonly DELIVERY_ModelInterface _deliveryModelInterface;
        readonly DELIVERY_ReadModelInterface _deliveryReadModelInterface;
        readonly TECHNO_COMM_ReadModelInterface _technorailReadModelInterface;

        ServiceOrderToProcessTuple _currentValue;
        DateTime? _processUpToDateTime;
        ClassOfService[] _classesOfService;
        int[] _ordersId;

        public ServiceOrdersToProcessEnumerator(DELIVERY_ModelInterface deliveryModelInterface,
            DELIVERY_ReadModelInterface deliveryReadModelInterface,
            TECHNO_COMM_ReadModelInterface technorailReadModelInterface,
            ClassOfService[] classesOfService,
            int[] ordersId = null)
        {
            if (deliveryModelInterface == null)
                throw new ArgumentNullException("deliveryModelInterface");
            if (deliveryReadModelInterface == null)
                throw new ArgumentNullException("deliveryReadModelInterface");
            if (technorailReadModelInterface == null)
                throw new ArgumentNullException("technorailReadModelInterface");

            _deliveryModelInterface = deliveryModelInterface;
            _deliveryReadModelInterface = deliveryReadModelInterface;
            _technorailReadModelInterface = technorailReadModelInterface;
            _classesOfService = classesOfService;
            _ordersId = ordersId;
        }
        
        public ServiceOrderToProcessTuple Current
        {
            get
            {
                return _currentValue;
            }
        }

        object IEnumerator.Current
        {
            get
            {
                return _currentValue;
            }
        }

        public void Dispose()
        {
            _currentValue = null;
        }

        public bool MoveNext()
        {
            ServiceOrderToProcess serviceOrder;
            bool success;
            string errorMessage;
            while ((serviceOrder = _deliveryReadModelInterface
                .GetAndLockServiceOrderToProcess(_processUpToDateTime, _classesOfService)) != null)
            {
                success = true;
                errorMessage = null;
                _processUpToDateTime = serviceOrder.NextDateTimeToProcessFrom;
                
                if (_ordersId != null && _ordersId.Any() && !_ordersId.Contains(serviceOrder.OrderId))
                {
                    _deliveryModelInterface.ResetServiceOrderToProcess(
                        serviceOrder.ServiceId, 
                        serviceOrder.OrderId);
                    continue;
                }

                var order = _technorailReadModelInterface.GetDeliveryServiceOrder(serviceOrder.OrderId);
                if (order == null)
                {
                    errorMessage = "{0} Service Order {1} not found.".FormatEx(_classesOfService, serviceOrder.OrderId);
                    success = false;
                }

                _currentValue = new ServiceOrderToProcessTuple(serviceOrder, order, _deliveryModelInterface, 
                                                                success, errorMessage);
                return true;
            }

            return false;
        }

        public void Reset()
        {
            _processUpToDateTime = null;
            _currentValue = null;
        }

        public IEnumerator<ServiceOrderToProcessTuple> GetEnumerator()
        {
            return this;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this;
        }
    }
}
