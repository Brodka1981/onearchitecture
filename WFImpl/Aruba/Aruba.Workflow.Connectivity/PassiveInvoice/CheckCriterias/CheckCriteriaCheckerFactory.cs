using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.CheckCriterias
{
    public static class CheckCriteriaCheckerFactory
    {
        private readonly static Assembly ConnectivityAssembly = typeof(ICheckCriteriaChecker).Assembly;
        private readonly static Dictionary<string, Type> CheckerTypesCache = new Dictionary<string, Type>();

        public static ICheckCriteriaChecker GetCheckerFromCheckCriteriaId(int checkCriteriaId, WorkContext workContext)
        {
            var checkCriteria = workContext.DeliveryReadModelInterface.PassiveInvoiceGetCheckCriterias()
                .FirstOrDefault(x => x.PassiveInvoiceCheckCriteriaId == checkCriteriaId);
            if (checkCriteria == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIAIDNOTVALID.AddPar(checkCriteriaId));
            }

            var type = GetCheckerType(checkCriteria.CheckerClassName);
            if (type == null)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIA_CLASSNOTFOUND.AddPar(checkCriteria.CheckerClassName));
            }

            try
            {
                var instance = Activator.CreateInstance(type, workContext) as ICheckCriteriaChecker;
                if (instance == null)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIA_CLASSINVALID.AddPar(type.FullName));
                }

                return instance;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_CHECKCRITERIA_CLASSINVALID.AddPar(type.FullName), ex);
            }
        }

        private static Type GetCheckerType(string checkerClassName)
        {
            lock (CheckerTypesCache)
            {
                if (!CheckerTypesCache.ContainsKey(checkerClassName))
                {
                    CheckerTypesCache[checkerClassName] = ConnectivityAssembly.GetType(checkerClassName);
                }

                return CheckerTypesCache[checkerClassName];
            }
        }

    }
}
