using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Globalization;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPCleanFiberCartSavedOfferConfigurations : OperationBase<DTO.CleanFiberCartSavedOfferConfigurationsParameter, ReadModel.CleanFiberCartSavedOfferConfigurationsResult, NullWorkflowOperationValidator<DTO.CleanFiberCartSavedOfferConfigurationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCleanFiberCartSavedOfferConfigurations(DTO.CleanFiberCartSavedOfferConfigurationsParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            DateTime configurationSavedBeforeUtc = DateTime.UtcNow;

            try
            {
                TimeSpan configurationValidityPeriod;
                if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.SavedOfferConfiguration.ValidityPeriod"), CultureInfo.InvariantCulture, out configurationValidityPeriod))
                {
                    configurationSavedBeforeUtc = configurationSavedBeforeUtc.Subtract(configurationValidityPeriod);
                }

                int deletedCount = deliveryModelInterface.DeleteFiberCartSavedOfferConfigurations(configurationSavedBeforeUtc);

                Result = new ReadModel.CleanFiberCartSavedOfferConfigurationsResult
                {
                    Deleted = deletedCount
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_CARTSAVEDOFFER_CLEANUPCONFIG_PROCESSINGFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}
