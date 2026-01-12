using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using Aruba.Business.ReadModel.COMM;
using Aruba.Interfaces.Common;
using Aruba.Managment.DAL.FullDAL;
using Aruba.Provisioning.Gateway;
using System.Data.Entity.Core.Objects;
using Aruba.ServiceReferences;
using Aruba.Business.DTO;
using Aruba.ServiceReferences.CloudComputing;
using Aruba.Interfaces.ReadModel;

namespace Aruba.Interfaces.Model
{
    public class SERV_ModelInterface : ModelInterfaceBase
    {
        private class ServiceParametersWrapper
        {
            Dictionary<string, string> parameters;

            public ServiceParametersWrapper(Dictionary<string, string> serviceParameters)
            {
                parameters = serviceParameters;
            }

            public T GetValue<T>(string parameterName, bool isMandatory = true)
            {
                string serializedParameterValue;
                if (!parameters.TryGetValue(parameterName.ToUpperInvariant(), out serializedParameterValue))
                {
                    if (isMandatory)
                    {
                        throw new InvalidOperationException(String.Format("Cannot find value for parameter \"{0}\".", parameterName));
                    }
                    else
                    {
                        return default(T);
                    }
                }
                var expectedParameterType = typeof(T);
                T parameterValue;
                try
                {
                    parameterValue = (T)Convert.ChangeType(serializedParameterValue, expectedParameterType);
                }
                catch (Exception)
                {
                    throw new InvalidOperationException(String.Format("Cannot parse parameter's \"{0}\" value \"{1}\" as {2}.", parameterName, serializedParameterValue, expectedParameterType.FullName));
                }
                return parameterValue;
            }
        }

        ArubaDeliveryFullDAL deliveryDal = new ArubaDeliveryFullDAL();

        const int DefaultClassOfService = 1;

        //public SERV_ModelInterface(int companyID) : base(companyID)
        //{ }

        public SERV_ModelInterface(UserContext userContext)
            : base(userContext)
        {
        }



        //public List<KeyValuePair<int, int>> InsertServices(List<Aruba.Business.ReadModel.ContractElementProvisioningParameter> provisioningData, List<InternalProvisioningParameter> internalProvisioningData)
        //{
        //    var contractElementServiceCorrelation = new List<KeyValuePair<int, int>>();

        //    var groupedProvisioningParameters = provisioningData
        //        .GroupBy(records => records.ContractElementID)
        //        .ToDictionary(idGroup => idGroup.Key, idGroup => idGroup
        //            .GroupBy(records => records.ProvisioningTypeID)
        //            .ToDictionary(provisioningTypeGroup => provisioningTypeGroup.Key, provisioningTypeGroup => provisioningTypeGroup
        //                .ToDictionary(records => records.ParameterName.ToUpperInvariant(), records => records.ParameterValue)));

        //    var groupedProvisioningParametersByContractElementIDProvisioningTypeID = provisioningData
        //        .GroupBy(records => new {records.ContractElementID, records.ProvisioningTypeID})
        //        .Select(x => x.First());

        //    using (var dbContextTransaction = deliveryDal.Context.Database.BeginTransaction())
        //    {
        //        try
        //        {
        //            foreach (var element in groupedProvisioningParametersByContractElementIDProvisioningTypeID)
        //            {
        //                var internalParameters =
        //                    internalProvisioningData.Where(x => x.ProductID == element.ProductID && x.ProvisioningTypeID == element.ProvisioningTypeID)
        //                            .ToDictionary(k => k.ParameterName.ToUpperInvariant(), v => v.ParameterValue);

        //                var parameters = new ServiceParametersWrapper(internalParameters);
        //                var classOfService = parameters.GetValue<int>("ClassOfService", false);

        //                var insertedServiceID = InsertCommonServiceData(element.CompanyID, element.CustomerID, element.ProvisioningTypeID, element.ActivatedOnUtc,
        //                    element.ExpiresOnUtc, element.DeactivatedOnUtc, classOfService != default(int) ? classOfService : DefaultClassOfService, element.Quantity);

        //                var elementProvisioningParameters = groupedProvisioningParameters[element.ContractElementID][element.ProvisioningTypeID];
        //                InsertSpecializedServiceData((ProvisioningType)element.ProvisioningTypeID, insertedServiceID, elementProvisioningParameters);

        //                contractElementServiceCorrelation.Add(new KeyValuePair<int, int>(element.ContractElementID, insertedServiceID));
        //            }

        //            dbContextTransaction.Commit();
        //        }
        //        catch (Exception ex)
        //        {
        //            dbContextTransaction.Rollback();
        //            throw ex;
        //        }
        //    }

        //    return contractElementServiceCorrelation;
        //}

        //private int InsertCommonServiceData(int? companyID, int? customerID, int? provisioningTypeID, DateTime? activatedOnUtc, DateTime? expiresOnUtc, DateTime? deactivatedOnUtc, int? classOfServiceID, int? quantity)
        //{
        //    var serviceID = new ObjectParameter("ServiceID", typeof(int));
        //    deliveryDal.Context.InsertService(companyID, customerID, provisioningTypeID, activatedOnUtc, expiresOnUtc, deactivatedOnUtc,
        //        classOfServiceID, quantity, serviceID);

        //    return (int)serviceID.Value;
        //}

        //private void InsertSpecializedServiceData(ProvisioningType serviceType, int serviceID, Dictionary<string, string> serviceParameters)
        //{
        //    var parameters = new ServiceParametersWrapper(serviceParameters);
        //    switch (serviceType)
        //    {
        //        case ProvisioningType.Domain:
        //            deliveryDal.Context.InsertDomainService(
        //                serviceID,
        //                parameters.GetValue<string>("DomainName"),
        //                parameters.GetValue<string>("DomainTld"),
        //                parameters.GetValue<string>("AuthoritativeDNS1"),
        //                parameters.GetValue<string>("AuthoritativeDNS2"),
        //                parameters.GetValue<string>("AuthoritativeDNS3"),
        //                parameters.GetValue<string>("AuthoritativeDNS4"),
        //                parameters.GetValue<bool>("IsParked")
        //            );
        //            break;
        //        case ProvisioningType.WebHosting:
        //            deliveryDal.Context.InsertHostingService(
        //                serviceID,
        //                parameters.GetValue<bool>("HasPlesk"),
        //                parameters.GetValue<bool>("HasFtp")
        //                );
        //            break;
        //        case ProvisioningType.DomainDNS:
        //            deliveryDal.Context.InsertDnsService(
        //                serviceID,
        //                parameters.GetValue<string>("ZoneName"),
        //                parameters.GetValue<string>("AliasHost", false)
        //                );
        //            break;
        //        case ProvisioningType.DomainRedirect:
        //            deliveryDal.Context.InsertRedirectService(
        //                serviceID,
        //                parameters.GetValue<string>("RedirectUrl")
        //                );
        //            break;
        //        case ProvisioningType.SQLServer:
        //            deliveryDal.Context.InsertSqlServerDBService(
        //                serviceID,
        //                parameters.GetValue<string>("Hostname"),
        //                parameters.GetValue<string>("Username")
        //                );
        //            break;
        //        case ProvisioningType.MySQL:
        //            deliveryDal.Context.InsertMySqlDBService(
        //                serviceID,
        //                parameters.GetValue<string>("Hostname"),
        //                parameters.GetValue<string>("Username")
        //                );
        //            break;
        //        case ProvisioningType.Mailbox:
        //            deliveryDal.Context.InsertMailboxService(
        //                serviceID,
        //                parameters.GetValue<string>("MailboxName"));
        //            break;
        //        case ProvisioningType.PECMailbox:
        //            deliveryDal.Context.InsertPECMailboxService(
        //                serviceID,
        //                parameters.GetValue<string>("PECMailboxName"));
        //            break;
        //        case ProvisioningType.PECDomainCertification:
        //            deliveryDal.Context.InsertDomainCertificationService(
        //                serviceID,
        //                parameters.GetValue<string>("DomainName"),
        //                parameters.GetValue<string>("DomainTld"),
        //                (int)DomainCertificationType.Internal
        //                );
        //            break;
        //        case ProvisioningType.PECExternalDomainCertification:
        //            deliveryDal.Context.InsertDomainCertificationService(
        //                serviceID,
        //                parameters.GetValue<string>("DomainName"),
        //                parameters.GetValue<string>("DomainTld"),
        //                (int)DomainCertificationType.External
        //                );
        //            break;
        //    }
        //}
    }




}