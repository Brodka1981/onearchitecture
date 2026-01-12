using System;
using System.Linq;
using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public class ConventionManager : IConventionManager
    {
        private readonly IConventionCheckerFactory _conventionCheckFactory;
        private readonly IConventionReadModelInterface _comm_ReadModelInterface;

        public ConventionManager(IConventionCheckerFactory conventionCheckerFactory, IConventionReadModelInterface comm_ReadModelInterface)
        {
            if (conventionCheckerFactory == null) { throw new ArgumentNullException(nameof(conventionCheckerFactory)); }
            if (comm_ReadModelInterface == null) { throw new ArgumentNullException(nameof(comm_ReadModelInterface)); }

            _conventionCheckFactory = conventionCheckerFactory;
            _comm_ReadModelInterface = comm_ReadModelInterface;
        }

        public UserEnabledConventionCheckResult CheckUserEnabledToConvention(int serviceTypeId, string conventionCode, OwnerData ownerData)
        {
            UserEnabledConventionCheckResult result = null;

            //Effettua la validazione dei parametri della richiesta
            var internalRequest = new UserEnabledConventionCheckRequestInternal(serviceTypeId, conventionCode, ownerData);

            //Come prima cosa verifica se la convenzione è attiva
            if (IsConventionActive(internalRequest))
            {
                result = _conventionCheckFactory
                    .GetConventionChecker(serviceTypeId, conventionCode)
                    .CheckUserEnabledToConvention(internalRequest);
            }
            else
            {
                result = new UserEnabledConventionCheckResult
                {
                    Message = "Convenzione non attiva",
                    Success = false
                };
            }

            return result;
        }

        /// <summary>
        /// verifica che la convenzione ConventionCode sia attiva.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public bool IsConventionActive(UserEnabledConventionCheckRequestInternal request)
        {
            if (string.IsNullOrWhiteSpace(request.ConventionCode))
                throw new ArgumentException(@"Value cannot be null or whitespace.", nameof(request.ConventionCode));

            var serviceType = (Business.DTO.Enums.ServiceType)Enum.Parse(typeof(Business.DTO.Enums.ServiceType), request.ServiceTypeId.ToString());

            if (!Enum.IsDefined(typeof(Business.DTO.Enums.ServiceType), serviceType) && !serviceType.ToString().Contains(","))
            {
                throw new InvalidOperationException(
                    $@"{request.ServiceTypeId} is not an underlying value of the YourEnum enumeration.");
            }

            var convsData = _comm_ReadModelInterface.GetServiceConventionProducts(serviceType.ToString(), request.ConventionCode, DateTime.Now);

            return convsData.Any();
        }
    }
}