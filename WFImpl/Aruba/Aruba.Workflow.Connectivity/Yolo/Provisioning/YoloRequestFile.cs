using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Yolo
{
    public class YoloRequestFile
    {
        public string Filename { get; }
        public string FilePath { get; }
        public string ProcessedFilePath { get; }
        public string Content { get; private set; }

        public ReadModel.Enums.FiberServiceAdditionalServiceType ServiceType => Requests[0].AdditionalServiceType;
        public string BatchId => Requests[0].BatchId;
        public List<ReadModel.FiberYoloProvisioningRequestToSend> Requests { get; }

        private YoloRequestFile(List<ReadModel.FiberYoloProvisioningRequestToSend> requests)
        {
            Requests = requests;

            var storage = YoloFileStorage.For(ServiceType);

            Filename = storage.CreateRequestFilename(BatchId);
            FilePath = storage.GetRequestFilePath(Filename, isProcessed: false);
            ProcessedFilePath = storage.GetRequestFilePath(Filename, isProcessed: true);
        }

        public static List<YoloRequestFile> BatchRequests(List<ReadModel.FiberYoloProvisioningRequestToSend> requests)
        {
            return requests
                .GroupBy(request => new { request.AdditionalServiceType, request.BatchId })
                .Select(batch => new YoloRequestFile(batch.ToList()))
                .ToList();
        }

        public void WriteContent(YoloRequestFileRecordBuilder recordsBuilder)
        {
            var records = new List<Record>();
            foreach (ReadModel.FiberYoloProvisioningRequestToSend request in Requests)
            {
                try
                {
                    records.Add(recordsBuilder.CreateRecord(request));
                }
                catch (Exception ex)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_REQUESTCREATIONFAILURE.AddPar(request.RequestId), ex);
                }
            }

            try
            {
                Content = SerializeRecords(records);
            }
            catch (CsvHelperException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_REQUESTSERIALIZATIONFAILURE.AddPar(Filename, ServiceType.ToString(), BatchId, ex.ToString()));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_REQUESTSERIALIZATIONFAILURE.AddPar(Filename, ServiceType.ToString(), BatchId, "See SystemException for more details."), ex);
            }
        }

        public MemoryStream AsStream() => new MemoryStream(Encoding.UTF8.GetBytes(Content ?? string.Empty));

        private static string SerializeRecords(List<Record> records)
        {
            if (records.Count == 0) return string.Empty;

            var csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";" };

            using (var stringWriter = new StringWriter())
            using (var csvWriter = new CsvWriter(stringWriter, csvConfiguration))
            {
                csvWriter.WriteRecords(records);
                csvWriter.Flush();

                return stringWriter.ToString();
            }
        }

        public class Record
        {
            public string ServiceNumber { get; set; }
            public string ServiceType { get; set; }
            public string ServiceDuration { get; set; }
            public string CustomerType { get; set; }
            public string CompanyName { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Address { get; set; }
            public string ZipCode { get; set; }
            public string City { get; set; }
            public string ProvinceCode { get; set; }
            public string Mail { get; set; }
            public string Phone { get; set; }
            public string Mobile { get; set; }
            public string Maker { get; set; }
            public string Model { get; set; }

            [Name("Serial/IMEI")]
            public string DeviceSerialNumber { get; set; }

            public string Dimension { get; set; }
            public string DocumentDate { get; set; }
            public string DocumentNumber { get; set; }
            public string ProductValue { get; set; }
            public string DiscountedProductValue { get; set; }
            public string ReferenceCode { get; set; }
            public string Action { get; set; }

            [Name("Return Service Number")]
            public string ReturnServiceNumber { get; set; }

            public string Technology { get; set; }
            public string TaxCode { get; set; }
            public string VatCode { get; set; }
            public string Dealer { get; set; }
            public string DealerID { get; set; }
            public string Pin { get; set; }
            public string ActionDate { get; set; }
        }
    }

    public class YoloRequestFileRecordBuilder
    {
        private readonly CUST_ReadModelInterface custReadModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        public YoloRequestFileRecordBuilder(DELIVERY_ReadModelInterface deliveryReadModelInterface, CUST_ReadModelInterface custReadModelInterface)
        {
            this.deliveryReadModelInterface = deliveryReadModelInterface;
            this.custReadModelInterface = custReadModelInterface;
        }

        public YoloRequestFile.Record CreateRecord(ReadModel.FiberYoloProvisioningRequestToSend request)
        {
            switch (request.ActionType)
            {
                case ReadModel.Enums.FiberYoloProvisioningRequestActionType.Activation:
                    return CreateActivationRecord(request);

                case ReadModel.Enums.FiberYoloProvisioningRequestActionType.Deactivation:
                    return CreateDeactivationRecord(request);
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"{nameof(YoloRequestFileRecordBuilder)}.{nameof(CreateRecord)}", request.ActionType.ToString()));
        }

        private YoloRequestFile.Record CreateActivationRecord(ReadModel.FiberYoloProvisioningRequestToSend request)
        {
            ReadModel.CustomerInfo customer = custReadModelInterface.GetCustomer(request.Login, request.CustomerId.ToString());

            bool isCompany = customer.ContactData.SubjectLegalTypeID != (int)ReadModel.Enums.CustomerTypes.PersonaFisica;

            string phoneNumber = !string.IsNullOrWhiteSpace(customer.ContactData.MobilePhoneNumber?.Number)
                ? customer.ContactData.MobilePhoneNumber.ToString()
                : customer.ContactData.PhoneNumber?.ToString();

            var record = new YoloRequestFile.Record
            {
                Action = request.ActionTypeCode,
                ActionDate = request.ActionDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
                ServiceType = MapYoloServiceType(request.AdditionalServiceType),
                ServiceNumber = request.ServiceNumber,

                CustomerType = isCompany ? "G" : "F",
                FirstName = NormalizeTextEntry(customer.ContactData.FirstName),
                LastName = NormalizeTextEntry(customer.ContactData.LastName),
                CompanyName = NormalizeTextEntry(customer.ContactData.BusinessName),
                Mail = NormalizeTextEntry(customer.ContactData.Email),
                Mobile = NormalizeTextEntry(phoneNumber),
                TaxCode = NormalizeTextEntry(customer.ContactData.FiscalCode),
                VatCode = NormalizeTextEntry(customer.ContactData.VatNumber1)
            };

            switch (request.AdditionalServiceType)
            {
                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                    MapCyberSecurityActivationFields(record, request);
                    break;

                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                    MapHomeAssistanceActivationFields(record, request);
                    break;
            }

            return record;
        }

        private static string NormalizeTextEntry(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return null;

            return Regex.Replace(input, @"\s", " ").Trim();
        }

        private YoloRequestFile.Record CreateDeactivationRecord(ReadModel.FiberYoloProvisioningRequestToSend request) => new YoloRequestFile.Record
        {
            Action = request.ActionTypeCode,
            ActionDate = request.ActionDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            ServiceType = MapYoloServiceType(request.AdditionalServiceType),
            ServiceNumber = request.ServiceNumber
        };

        private void MapCyberSecurityActivationFields(YoloRequestFile.Record record, ReadModel.FiberYoloProvisioningRequestToSend request)
        {
            ReadModel.FiberYoloCyberSecurityService service = deliveryReadModelInterface.GetFiberYoloCyberSecurityService(additionalServiceId: request.AdditionalServiceId);

            bool isAdditionalYoloService = request.ServiceNumber != service.ServiceNumber;

            string serialNumber = isAdditionalYoloService ? service.SerialNumber2 : service.SerialNumber1;
            string referenceCode = isAdditionalYoloService ? service.ServiceNumber : null;

            record.DeviceSerialNumber = NormalizeTextEntry(serialNumber);
            record.ReferenceCode = NormalizeTextEntry(referenceCode);
        }

        private void MapHomeAssistanceActivationFields(YoloRequestFile.Record record, ReadModel.FiberYoloProvisioningRequestToSend request)
        {
            ReadModel.FiberYoloHomeAssistanceService service = deliveryReadModelInterface.GetFiberYoloHomeAssistanceService(additionalServiceId: request.AdditionalServiceId);

            string fullAddress = !string.IsNullOrWhiteSpace(service.AddressNumberExtension)
                ? $"{service.AddressName} {service.AddressNumber}/{service.AddressNumberExtension}"
                : $"{service.AddressName} {service.AddressNumber}";

            record.Address = NormalizeTextEntry(fullAddress);
            record.ZipCode = NormalizeTextEntry(service.ZipCode);
            record.City = NormalizeTextEntry(service.CityName);
            record.ProvinceCode = NormalizeTextEntry(service.ProvinceCode);
        }

        private static string MapYoloServiceType(ReadModel.Enums.FiberServiceAdditionalServiceType serviceType)
        {
            switch (serviceType)
            {
                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloCyberSecurityPlus:
                    return "CYBERSECURITY";

                case ReadModel.Enums.FiberServiceAdditionalServiceType.YoloHomeAssistance:
                    return "PROTEZIONE CASA";
            }

            throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"{nameof(YoloRequestFileRecordBuilder)}.{nameof(MapYoloServiceType)}", serviceType.ToString()));
        }
    }
}
