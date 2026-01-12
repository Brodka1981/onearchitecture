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
using ReadModel = Aruba.Business.ReadModel;

namespace Aruba.Workflow.Connectivity.Yolo
{
    public class YoloResultFile
    {
        public string Filename { get; }
        public string FilePath { get; }
        public string ProcessedFilePath { get; }
        public string Content { get; }

        public YoloResultFile(YoloFileStorage storage, string filename, string content)
        {
            Filename = filename;
            FilePath = storage.GetResultFilePath(filename, isProcessed: false);
            ProcessedFilePath = storage.GetResultFilePath(filename, isProcessed: true);
            Content = content;
        }

        public List<Result> ReadContent()
        {
            List<Record> records;
            try
            {
                records = ParseRecords();
            }
            catch (CsvHelperException ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_RESULTPARSINGFAILURE.AddPar(Filename, ex.ToString()));
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_RESULTPARSINGFAILURE.AddPar(Filename, "See SystemException for more details."), ex);
            }

            return records.Select(record => new Result(record, this)).ToList();
        }

        private List<Record> ParseRecords()
        {
            if (string.IsNullOrWhiteSpace(Content)) return new List<Record>();

            var csvConfiguration = new CsvConfiguration(CultureInfo.InvariantCulture) { Delimiter = ";" };

            using (var stringReader = new StringReader(Content))
            using (var csvReader = new CsvReader(stringReader, csvConfiguration))
            {
                return csvReader.GetRecords<Record>().ToList();
            }
        }

        public class Record
        {
            public string ServiceNumber { get; set; }
            public string Action { get; set; }

            [Name("Esito")]
            public string Status { get; set; }

            [Name("Messaggio")]
            [Default(null)]
            public string Reason { get; set; }
        }

        public class Result
        {
            private readonly Record record;

            public ReadModel.FiberYoloProvisioningRequestPendingResult Request { get; private set; }
            public bool IsSuccess => string.Equals(record.Status, "OK", StringComparison.InvariantCultureIgnoreCase);
            public string ResultReason => record.Reason;
            public string ResultFilename { get; }
            public string ResultFilePath { get; }
            public bool IsValid => !string.IsNullOrWhiteSpace(record.ServiceNumber) && !string.IsNullOrWhiteSpace(record.Action);

            public Result(Record record, YoloResultFile file)
            {
                this.record = record;
                ResultFilename = file.Filename;
                ResultFilePath = file.FilePath;
            }

            public void EnsureValid(DELIVERY_ReadModelInterface deliveryReadModelInterface)
            {
                if (!IsValid) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_RESULTPARSINGFAILURE.AddPar(ResultFilename, "Entry has no mandatory ServiceNumber and/or Action value."));

                Request = deliveryReadModelInterface.GetFiberYoloProvisioningRequestPendingResult(record.ServiceNumber.Trim(), MapYoloActionType(record.Action.Trim()));

                if (Request == null) throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_RESULTNOTEXPECTED.AddPar(record.ServiceNumber, record.Action, ResultFilename));
            }

            public string ToShortDescription()
            {
                string outcome = !string.IsNullOrWhiteSpace(record.Reason)
                    ? $"{record.Status} - {record.Reason}"
                    : record.Status;

                return $"[{record.Action}] {record.ServiceNumber} [{outcome}]";
            }

            public bool IsDuplicate(Result other) => Request != null && other.Request != null && string.Equals(Request.ServiceNumber, other.Request.ServiceNumber, StringComparison.InvariantCultureIgnoreCase) && Request.ActionType == other.Request.ActionType;

            private static ReadModel.Enums.FiberYoloProvisioningRequestActionType MapYoloActionType(string actionTypeCode)
            {
                switch (actionTypeCode)
                {
                    case "A":
                        return ReadModel.Enums.FiberYoloProvisioningRequestActionType.Activation;

                    case "D":
                        return ReadModel.Enums.FiberYoloProvisioningRequestActionType.Deactivation;
                }

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_YOLOSERVICE_PROVISIONING_MAPPINGNOTDEFINED.AddPar($"{nameof(YoloResultFile)}.{nameof(MapYoloActionType)}", actionTypeCode));
            }
        }
    }
}
