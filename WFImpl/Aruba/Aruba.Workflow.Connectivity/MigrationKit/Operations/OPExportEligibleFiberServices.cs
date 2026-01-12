using Aruba.Interfaces.Connectivity.MessageNet;
using Aruba.Interfaces.ReadModel;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using Acs = Aruba.Interfaces.Connectivity.Acs;
using DTO = Aruba.Business.DTO;
using ReadModel = Aruba.Business.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Interfaces.Common;
using System.IO;
using Aruba.Technorail.DAL;
using CsvHelper;
using System.Globalization;
using Aruba.Workflow.Connectivity.MigrationKit.CsvUtilities;
using Aruba.Business.ReadModel.CONNECTIVITY.MigrationKit;
using System.Collections.Generic;
using System.Text;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPExportEligibleFiberServices : OperationBase<DTO.MigrationKitEligibleFiberServicesParameters, ReadModel.MigrationKitExportCsvResponse, NullWorkflowOperationValidator<DTO.MigrationKitEligibleFiberServicesParameters>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private ReadModel.MigrationKitGetFilterDataResponse filterData;

        public OPExportEligibleFiberServices(DTO.MigrationKitEligibleFiberServicesParameters parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
        }

        public override void Run()
        {
            filterData = deliveryReadModelInterface.GetMigrationKitFilterData();

            var services = deliveryReadModelInterface.MigrationKitGetEligibleFiberServices(Parameter.ProviderId,
                Parameter.ServiceId, Parameter.ServiceStatus,
                Parameter.RegionId, Parameter.ProvinceCode,
                (int)Parameter.PopFilterType, Parameter.PopFilter,
                Parameter.Kit, Parameter.Svlan, Parameter.Cvlan);

            Result = new ReadModel.MigrationKitExportCsvResponse
            {
                CsvContent = GenerateCsvContent(services),
                CsvFileName = GenerateCsvFileName()
            };
        }

        private string GenerateCsvContent(List<ReadModel.MigrationKitEligibleFiberServiceRow> services)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var streamWriter = new StreamWriter(memoryStream, Encoding.Default, 4096, true))
                using (var csvWriter = new CsvWriter(streamWriter, Shared.CsvParserCulture, true))
                {
                    csvWriter.Context.RegisterClassMap<MigrationKitEligibleFiberServiceMap>();

                    csvWriter.WriteHeader<MigrationKitEligibleFiberServiceCsvRow>();
                    csvWriter.NextRecord();

                    foreach (var service in services)
                    {
                        csvWriter.WriteRecord(MapCsvRecord(service));
                        csvWriter.NextRecord();
                    }
                }

                memoryStream.Position = 0;

                using (var streamReader = new StreamReader(memoryStream))
                {
                    return streamReader.ReadToEnd();
                }
            }
        }

        private MigrationKitEligibleFiberServiceCsvRow MapCsvRecord(ReadModel.MigrationKitEligibleFiberServiceRow service)
        {
            var region = filterData.Regions.First(r => r.Id == service.RegionId);

            var result = new MigrationKitEligibleFiberServiceCsvRow
            {
                ProviderId = service.ProviderId,
                OrderId = service.OrderId,
                ServiceId = service.ServiceId,
                Region = region.Name,
                Province = service.ProvinceCode,
                Pop = service.Pop,
                SourceKit = service.Kit,
                SourceSvlan = service.Svlan ?? 0,
                SourceCvlan = service.Cvlan ?? 0,
                LineStatus = Enum.GetName(typeof(ReadModel.Enums.ConnectivityServiceStatus), service.ServiceStatus),
                DefaultKit = service.DefaultKit
            };

            return result;
        }

        private string GenerateCsvFileName()
        {
            var nameBuilder = new StringBuilder();

            nameBuilder.Append("Export_");
            nameBuilder.Append(Enum.GetName(typeof(ReadModel.Enums.FiberServiceProvider), Parameter.ProviderId)).Append("_");

            if (Parameter.ServiceId.HasValue)
                AppendSectionSafe(nameBuilder, Parameter.ServiceId.Value.ToString());

            if (Parameter.ServiceStatus.HasValue)
                AppendSectionSafe(nameBuilder, Enum.GetName(typeof(ReadModel.Enums.ConnectivityServiceStatus), Parameter.ServiceStatus));

            if (Parameter.RegionId.HasValue)
            {
                var regionName = "";
                AppendSectionSafe(nameBuilder, regionName);
            }

            if (!string.IsNullOrEmpty(Parameter.ProvinceCode))
                AppendSectionSafe(nameBuilder, Parameter.ProvinceCode);

            if (!string.IsNullOrEmpty(Parameter.PopFilter))
                AppendSectionSafe(nameBuilder, Parameter.PopFilter);

            if (!string.IsNullOrEmpty(Parameter.Kit))
                AppendSectionSafe(nameBuilder, Parameter.Kit);

            if (Parameter.Svlan.HasValue)
                AppendSectionSafe(nameBuilder, Parameter.Svlan.ToString());

            if (Parameter.Cvlan.HasValue)
                AppendSectionSafe(nameBuilder, Parameter.Cvlan.ToString());

            nameBuilder.Append(DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            nameBuilder.Append(".csv");

            return nameBuilder.ToString();
        }

        private static void AppendSectionSafe(StringBuilder builder, string value) => builder.Append($"{value.RemoveIllegalChars()}_");

        public override void Reverse()
        {

        }
    }
}
