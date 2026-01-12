using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Etl
{
    public static class EtlFactory
    {
        private readonly static Assembly ConnectivityAssembly = typeof(IPassiveInvoiceEtl).Assembly;
        private readonly static Dictionary<string, Type> EtlTypesCache = new Dictionary<string, Type>();

        public static IPassiveInvoiceEtl GetEtlFromInvoiceType(int invoiceTypeId, DELIVERY_ReadModelInterface deliveryReadModelInterface)
        {
            var invoiceType = deliveryReadModelInterface.PassiveInvoiceGetType(invoiceTypeId);
            if (invoiceType == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_TYPEIDNOTVALID.AddPar(invoiceTypeId));
            }

            var type = GetEtlType(invoiceType.EtlClassName);
            if (type == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_ETL_CLASSNOTFOUND.AddPar(invoiceType.EtlClassName));
            }

            try
            {
                var instance = Activator.CreateInstance(type) as IPassiveInvoiceEtl;
                if (instance == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_ETL_CLASSINVALID.AddPar(type.FullName));
                }

                return instance;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_ETL_CLASSINVALID.AddPar(type.FullName), ex);
            }
        }

        private static Type GetEtlType(string etlClassName)
        {
            lock (EtlTypesCache)
            {
                if (!EtlTypesCache.ContainsKey(etlClassName))
                {
                    EtlTypesCache[etlClassName] = ConnectivityAssembly.GetType(etlClassName);
                }

                return EtlTypesCache[etlClassName];
            }
        }
    }
}
