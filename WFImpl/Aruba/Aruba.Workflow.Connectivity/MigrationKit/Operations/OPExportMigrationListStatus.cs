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
using Aruba.Interfaces.ReadModel;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPExportMigrationListStatus : OperationBase<DTO.OnlyMigrationKitListId, ReadModel.MigrationKitExportCsvResponse, NullWorkflowOperationValidator<DTO.OnlyMigrationKitListId>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        private DELIVERY_ModelInterface deliveryModelInterface;
        private ReadModel.MigrationKitGetFilterDataResponse filterData;
        private ReadModel.MigrationKitGetMigrationListsRow list;

        public OPExportMigrationListStatus(DTO.OnlyMigrationKitListId parameter) : base(parameter)
        {
            this.deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            this.deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
        }

        public override void Run()
        {
            filterData = deliveryReadModelInterface.GetMigrationKitFilterData();
            list = deliveryReadModelInterface.GetMigrationKitListByListId(Parameter.ListId);
            var linesOfList = deliveryReadModelInterface.GetMigrationKitLines(Parameter.ListId, null, null, null, null, null, null, null, null, null, null, null, null);

            Result = new ReadModel.MigrationKitExportCsvResponse
            {
                CsvContent = GenerateCsvContent(linesOfList),
                CsvFileName = GenerateCsvFileName()
            };
        }

        private string GenerateCsvContent(List<ReadModel.MigrationKitGetMigrationLineRow> lines)
        {
            using (var memoryStream = new MemoryStream())
            {
                using (var streamWriter = new StreamWriter(memoryStream, Encoding.Default, 4096, true))
                using (var csvWriter = new CsvWriter(streamWriter, Shared.CsvParserCulture, true))
                {
                    csvWriter.Context.RegisterClassMap<MigrationKitEligibleFiberServiceMap>();

                    csvWriter.WriteHeader<MigrationKitMigrationStatusCsvRow>();
                    csvWriter.NextRecord();

                    foreach (var line in lines)
                    {
                        csvWriter.WriteRecord(MapCsvRecord(line));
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

        private MigrationKitMigrationStatusCsvRow MapCsvRecord(ReadModel.MigrationKitGetMigrationLineRow line)
        {
            var fiberService = deliveryReadModelInterface.GetFiberService(line.FiberServiceId);
            var region = filterData.Regions.First(r => r.Id == line.RegionId);

            ReadModel.FiberServiceWorkOrder workOrder = null;
            ReadModel.FiberServiceOperation lastOperation = null;

            if (line.WorkOrderId.HasValue)
            {
                workOrder = deliveryReadModelInterface.GetFiberServiceWorkOrder(line.WorkOrderId.Value);
                var operation = deliveryReadModelInterface.GetFiberServiceOperations(line.FiberServiceId, line.WorkOrderId);
                lastOperation = operation.Operations.OrderByDescending(op => op.RequestDateUtc).FirstOrDefault();
            }

            var result = new MigrationKitMigrationStatusCsvRow
            {
                ProviderId = list.FiberServiceProviderId,
                TargetListName = list.Name,
                KitMigrationTargetLineId = line.MigrationKitLineId,
                KitMigrationTargetListId = list.MigrationKitListId,
                OrderId = fiberService.OrderID ?? 0,
                ServiceId = line.FiberServiceId,
                WorkOrderId = line.WorkOrderId ?? 0,
                Region = region.Name,
                Province = line.ProvinceCode,
                Pop = line.Pop,
                SourceKit = line.SourceKit,
                SourceSvlan = line.SourceSvlan,
                SourceCvlan = line.SourceCvlan,
                TargetKit = line.TargetKit,
                TargetSvlan = line.TargetSvlan ?? 0,
                TargetCvlan = line.TargetCvlan ?? 0,
                CreatedDate = line.CreatedOnUtc.ToLocalTime().ToString("dd/MM/yyyy"),
                CreatedById = line.CreatedByUser,
                LastModifiedDate = line.LastModifiedOnUtc?.ToLocalTime().ToString("dd/MM/yyyy") ?? "",
                LastModifiedById = line.LastModifiedByUser,
                IsDeleted = list.IsDeleted,
                WorkOrderStatus = Enum.GetName(typeof(ReadModel.Enums.FiberServiceWorkOrderStatus), line.FiberServiceWorkOrderStatusId),
                LineStatus = Enum.GetName(typeof(ReadModel.Enums.ConnectivityServiceStatus), line.ConnectivityServiceStatusId),
                Event = lastOperation != null ? Enum.GetName(typeof(ReadModel.Enums.FiberServiceWorkOrderType), lastOperation.EventType) : "",
                EventDate = lastOperation?.RequestDateUtc.ToLocalTime().ToString("dd/MM/yyyy"),
                EventReasonMessage = lastOperation?.ResponseReasonMessage,
                EventSource = lastOperation?.Source,
                EventProcessingAttempts = lastOperation?.ProcessingAttempt
            };

            return result;
        }

        private string GenerateCsvFileName()
        {
            var nameBuilder = new StringBuilder();

            nameBuilder.Append("Export_");
            nameBuilder.Append(Enum.GetName(typeof(ReadModel.Enums.FiberServiceProvider), list.FiberServiceProviderId)).Append("_");

            nameBuilder.Append(DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            nameBuilder.Append(".csv");

            return nameBuilder.ToString();
        }

        public override void Reverse()
        {

        }
    }
}