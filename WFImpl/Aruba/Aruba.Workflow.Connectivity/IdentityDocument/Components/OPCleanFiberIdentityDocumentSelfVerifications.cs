using Aruba.Interfaces.Model;
using Aruba.MessageBrokerSystem.Entities;
using System;
using System.Configuration;
using System.Globalization;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity
{
    public class OPCleanFiberIdentityDocumentSelfVerifications : OperationBase<DTO.CleanFiberIdentityDocumentSelfVerificationsParameter, ReadModel.CleanFiberIdentityDocumentSelfVerificationsResult, NullWorkflowOperationValidator<DTO.CleanFiberIdentityDocumentSelfVerificationsParameter>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        public OPCleanFiberIdentityDocumentSelfVerifications(DTO.CleanFiberIdentityDocumentSelfVerificationsParameter parameter) : base(parameter) { }

        public override void Run()
        {
            var deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);

            try
            {
                DateTime verificationRequestedBeforeUtc = DateTime.UtcNow;

                TimeSpan unverifiedDataStoragePeriod;
                if (TimeSpan.TryParse(ConfigurationManager.AppSettings.Get("Fiber.IdentityDocument.SelfVerification.UnverifiedDataStoragePeriod"), CultureInfo.InvariantCulture, out unverifiedDataStoragePeriod))
                {
                    verificationRequestedBeforeUtc = verificationRequestedBeforeUtc.Subtract(unverifiedDataStoragePeriod);
                }

                int deletedCount = deliveryModelInterface.DeleteFiberServiceIdentityDocumentSelfVerifications(verificationRequestedBeforeUtc);

                Result = new ReadModel.CleanFiberIdentityDocumentSelfVerificationsResult
                {
                    Deleted = deletedCount
                };
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_IDENTITYDOCUMENT_SELFVERIFICATION_CLEANPROCESSINGFAILURE, ex);
            }
        }

        public override void Reverse()
        {
        }
    }
}
