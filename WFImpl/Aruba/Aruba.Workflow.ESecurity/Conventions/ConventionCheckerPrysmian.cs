using Aruba.Business.DTO.TECHNORAIL.ESecurity.Conventions;
using Aruba.Workflow.ESecurity.Conventions.Config;
using System;
using System.Linq;

namespace Aruba.Workflow.ESecurity.Conventions
{
    [Obsolete("Utilizzare le funzionalità del CommonService")]
    public class ConventionCheckerPrysmian : IConventionChecker
    {
        private readonly PrysmianConventionConfigurationSection _config;
        public int ServiceTypeId { get { return _config.ServiceTypeId; } }
        public string ConventionCode { get { return _config.ConventionCode; } }

        public ConventionCheckerPrysmian(PrysmianConventionConfigurationSection config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            _config = config;
        }

        /// <summary>
        /// Check if request user is enabled for request convention
        /// 1. convention exists
        /// 2. convention is enabled for user
        /// The only enabled convention is Prysmian
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public UserEnabledConventionCheckResult CheckUserEnabledToConvention(UserEnabledConventionCheckRequestInternal request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            UserEnabledConventionCheckResult res = new UserEnabledConventionCheckResult
            {
                Success = false
            };

            // al momento verificare solo prysmian
            if (!CheckEmailDomain(request, _config))
            {
                res.Message = "Casella e-mail non valida per la convenzione richiesta";
                return res;
            }

            res.Success = true;
            return res;
        }

        /// <summary>
        /// Prysmian Convention is enabled for a user only if email address domain is prysmiangroup.com
        /// </summary>
        /// <param name="request"></param>
        /// <param name="config"></param>
        /// <returns></returns>
        private bool CheckEmailDomain(UserEnabledConventionCheckRequestInternal request, PrysmianConventionConfigurationSection config)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (config == null) throw new ArgumentNullException(nameof(config));

            var allDomainsAreValid =
                config.EmailDomains.Count == 1 &&
                config.EmailDomains.Single().Equals("*");

            var isValidEmail =
                allDomainsAreValid ||
                config.EmailDomains.Any(x => x.Equals(request.OwnerData.Email.Host, StringComparison.CurrentCultureIgnoreCase));

            return isValidEmail;
        }
    }
}