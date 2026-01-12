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
using System.Text;
using CsvHelper.Configuration;
using Aruba.Workflow.Connectivity.MigrationKit.CsvUtilities;
using System.IO;
using CsvHelper;
using Aruba.Business.DTO.CONNECTIVITY.MigrationKit;
using Aruba.Interfaces.Model;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPCreateMigrationList : OperationBase<DTO.MigrationKitCreateListRequest, ReadModel.MigrationKitCreateListResponse, NullWorkflowOperationValidator<DTO.MigrationKitCreateListRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        DELIVERY_ReadModelInterface deliveryReadModelInterface;
        MigrationKitUtilities migrationKitUtilities;

        public OPCreateMigrationList(DTO.MigrationKitCreateListRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            migrationKitUtilities = new MigrationKitUtilities(deliveryReadModelInterface, null);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitCreateListResponse();

            deliveryReadModelInterface.BeginTransaction();

            try
            {
                var filterData = deliveryReadModelInterface.GetMigrationKitFilterData();

                if (string.IsNullOrEmpty(Parameter.SourceContent))
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_INVALIDCSVCONTENT);
                }

                if (!filterData.Providers.Select(p => p.Id).Contains(Parameter.ProviderId))
                {
                    throw new Exception("Il provider specificato non è valido");
                }

                int listId = CreateMigrationList();
                ReadCsv(listId);

                deliveryReadModelInterface.CommitTransaction();

                Result.ListId = listId;
            }
            catch (WorkflowOperationException ex)
            {
                deliveryReadModelInterface.RollbackTransaction();

                throw;
            }
            catch (Exception ex)
            {
                deliveryReadModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.VLD_CONNECTIVITY_PROVISIONING_GENERIC_INVALIDREQUEST.AddPar(ex.Message), ex);
            }
        }

        private int CreateMigrationList()
        {
            var listId = deliveryReadModelInterface.InsertMigrationKitList(Parameter.Name, Parameter.ProviderId,
                Parameter.Description ?? string.Empty, Parameter.SourceFileName, Parameter.OperatorName);

            return listId;
        }

        private void ReadCsv(int listId)
        {
            var buffer = Encoding.Default.GetBytes(Parameter.SourceContent);
            var recordCount = 0;

            var csvConfiguration = new CsvConfiguration(Shared.CsvParserCulture)
            {

            };

            using (var memoryStream = new MemoryStream(buffer))
            using (var streamReader = new StreamReader(memoryStream))
            using (var csvReader = new CsvReader(streamReader, csvConfiguration))
            {
                csvReader.Context.RegisterClassMap<MigrationKitImportLineMap>();

                while (csvReader.Read())
                {
                    recordCount++;
                    var record = csvReader.GetRecord<MigrationKitImportLineCsvRow>();

                    var checkResult = migrationKitUtilities.CheckFiberService(Parameter.ProviderId, record.ServiceId);
                    if (checkResult != MigrationKitUtilities.FiberServiceCheckResult.Ok)
                    {
                        throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_LINEILLEGALSTATE);
                    }

                    CreateAndAddMigrationLine(listId, record);
                }

                if (recordCount == 0)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_MIGRATIONKIT_INVALIDCSVCONTENT);
                }
            }
        }

        private void CreateAndAddMigrationLine(int listId, MigrationKitImportLineCsvRow row)
        {
            //var fiberService = deliveryReadModelInterface.GetFiberService(row.ServiceId);
            var serviceInfo = deliveryReadModelInterface.MigrationKitGetEligibleFiberServices(Parameter.ProviderId, row.ServiceId,
                null, null, null,
                0, null, null, null, null).FirstOrDefault();

            var lineId = deliveryReadModelInterface.InsertMigrationKitLine(listId, row.ServiceId, serviceInfo.RegionId, serviceInfo.ProvinceCode,
                serviceInfo.Pop, serviceInfo.Kit, serviceInfo.Svlan.Value, serviceInfo.Cvlan.Value, Parameter.OperatorName);
        }

        public override void Reverse()
        {

        }
    }
}
