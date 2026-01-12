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
using System.IO;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using Aruba.Workflow.Connectivity.MigrationKit.CsvUtilities;
using Aruba.Business.DTO.CONNECTIVITY.MigrationKit;
using System.Collections.Generic;

namespace Aruba.Workflow.Connectivity.MigrationKit.Operations
{
    public class OPValidateImportCsv : OperationBase<DTO.MigrationKitValidateImportCsvRequest, ReadModel.MigrationKitValidateImportCsvResponse, NullWorkflowOperationValidator<DTO.MigrationKitValidateImportCsvRequest>>
    {
        public override bool CanReverse { get { return false; } }
        public override bool CanRetry { get { return false; } }

        private DELIVERY_ReadModelInterface deliveryReadModelInterface;
        MigrationKitUtilities migrationKitUtilities;

        private class ErrorDetails
        {
            public int RecordNumber { get; set; }
            public int ServiceId { get; set; }
            public string Description { get; set; }
        }

        private int recordCount;
        private List<ErrorDetails> errors;

        public OPValidateImportCsv(DTO.MigrationKitValidateImportCsvRequest parameter) : base(parameter)
        {
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);
            migrationKitUtilities = new MigrationKitUtilities(deliveryReadModelInterface, null);
        }

        public override void Run()
        {
            Result = new ReadModel.MigrationKitValidateImportCsvResponse();
            Result.ErrorDescription = "";

            recordCount = 0;
            errors = new List<ErrorDetails>();

            var filterData = deliveryReadModelInterface.GetMigrationKitFilterData();

            try
            {
                if (string.IsNullOrEmpty(Parameter.CsvContent))
                {
                    throw new Exception("Contentuto Csv non valido");
                }

                if (!filterData.Providers.Select(p => p.Id).Contains(Parameter.ProviderId))
                {
                    throw new Exception("Il provider specificato non è valido");
                }

                ReadCsv();

                if (errors.Any())
                {
                    Result.ErrorDescription = string.Join(Environment.NewLine, errors.Select(e => $"Record n° {e.RecordNumber}, ServiceID {e.ServiceId}: {e.Description}"));
                }

                Result.TotalLines = recordCount;
            }
            catch (Exception ex)
            {
                Result.ErrorDescription = ex.Message;
            }

            Result.IsValid = string.IsNullOrEmpty(Result.ErrorDescription);
        }

        private void ReadCsv()
        {
            var buffer = Encoding.Default.GetBytes(Parameter.CsvContent);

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

                    try
                    {
                        var checkResult = migrationKitUtilities.CheckFiberService(Parameter.ProviderId, record.ServiceId);
                        if (checkResult != MigrationKitUtilities.FiberServiceCheckResult.Ok)
                        {
                            var error = new ErrorDetails
                            {
                                RecordNumber = recordCount,
                                ServiceId = record.ServiceId,
                                Description = MigrationKitUtilities.GetFiberServiceCheckResultString(checkResult)
                            };

                            errors.Add(error);
                        }
                    }
                    catch (Exception ex)
                    {
                        Result.ErrorDescription = ex.Message;
                        continue;
                    }
                }
            }
        }

        public override void Reverse()
        {

        }
    }
}
