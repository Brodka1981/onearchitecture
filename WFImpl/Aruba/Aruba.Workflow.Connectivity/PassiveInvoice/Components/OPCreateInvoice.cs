using Aruba.Interfaces.Model;
using Aruba.Interfaces.ReadModel;
using Aruba.MessageBrokerSystem.Entities;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Xml;
using DTO = Aruba.Business.DTO.CONNECTIVITY.PassiveInvoice;
using ReadModel = Aruba.Business.ReadModel.CONNECTIVITY.PassiveInvoice;

namespace Aruba.Workflow.Connectivity.PassiveInvoice.Components
{
    public class OPCreateInvoice : OperationBase<DTO.PassiveInvoiceCreateInvoiceRequest, ReadModel.PassiveInvoiceCreateInvoiceResponse, NullWorkflowOperationValidator<DTO.PassiveInvoiceCreateInvoiceRequest>>
    {
        public override bool CanReverse { get { return true; } }
        public override bool CanRetry { get { return false; } }

        private readonly DELIVERY_ModelInterface deliveryModelInterface;
        private readonly DELIVERY_ReadModelInterface deliveryReadModelInterface;

        private readonly XmlWriterSettings xmlWriterSettings;

        public OPCreateInvoice(DTO.PassiveInvoiceCreateInvoiceRequest parameter) : base(parameter)
        {
            deliveryModelInterface = new DELIVERY_ModelInterface(UserContext);
            deliveryReadModelInterface = new DELIVERY_ReadModelInterface(UserContext);

            xmlWriterSettings = new XmlWriterSettings()
            {
                OmitXmlDeclaration = true,
                Indent = false,
                NewLineOnAttributes = false
            };
        }

        public override void Run()
        {
            Result = new ReadModel.PassiveInvoiceCreateInvoiceResponse();

            try
            {
                var template = deliveryReadModelInterface.PassiveInvoiceGetTemplate(Parameter.TemplateId);
                var etl = EtlFactory.GetEtlFromInvoiceType(template.PassiveInvoiceTypeId, deliveryReadModelInterface);

                PreValidateFile(etl);

                var parseResult = ParseFile(etl);
                if (!parseResult.IsSuccess)
                {
                    throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_PARSEINVOICEFILE.AddPar(parseResult.ErrorDescription));
                }

                Result.Id = CreateDbRecords(parseResult);
            }
            catch (WorkflowOperationException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_INSERTINVOICE, ex);
            }
        }

        private void PreValidateFile(IPassiveInvoiceEtl etl)
        {
            var validateModel = new ValidateModel
            {
                FileContent = Parameter.FileContent
            };

            var validateResult = etl.Validate(validateModel);
            if (!validateResult.IsFileValid)
            {
                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_VALIDATEINVOICEFILE);
            }
        }

        private ParseResult ParseFile(IPassiveInvoiceEtl etl)
        {
            var parseModel = new ParseModel
            {
                FileContent = Parameter.FileContent
            };

            var parseResult = etl.Parse(parseModel);
            return parseResult;
        }

        private int CreateDbRecords(ParseResult parseResult)
        {
            Debug.WriteLine("Start");

            var stopwatch = new Stopwatch();

            deliveryModelInterface.BeginTransaction();

            try
            {
                var invoiceId = deliveryModelInterface.PassiveInvoiceCreateInvoice(Parameter.TemplateId,
                    Parameter.Number, Parameter.Date, Parameter.CurrencyId,
                    Parameter.TotalNoVat, Parameter.VatPercentage, Parameter.VatValue, Parameter.TotalVat,
                    Parameter.FileNamePdf, Parameter.InvoiceFileName);

                var executionId = deliveryModelInterface.PassiveInvoiceCreateInvoiceExecution(invoiceId, Parameter.OperatorName);

                stopwatch.Restart();

                foreach (var row in parseResult.Rows)
                {
                    var customDataXml = SerializeRowCustomData(row);

                    var itemId = deliveryModelInterface.PassiveInvoiceCreateInvoiceItem(invoiceId,
                        row.Normalized.Code, row.Normalized.Description, row.Normalized.ResourceId,
                        row.Normalized.PeriodStart, row.Normalized.PeriodEnd,
                        row.Normalized.Quantity, row.Normalized.UnitPrice, row.Normalized.TotalPrice,
                        customDataXml);
                }

                deliveryModelInterface.CommitTransaction();

                return invoiceId;
            }
            catch (Exception ex)
            {
                deliveryModelInterface.RollbackTransaction();

                throw new WorkflowOperationException(MessageCodesConnectivity.ERR_CONNECTIVITY_PASSIVEINVOICE_INSERTINVOICE, ex);
            }
            finally
            {
                stopwatch.Stop();
                Debug.WriteLine($"End {stopwatch.ElapsedMilliseconds} ms");
            }
        }

        private string SerializeRowCustomData(ParseRow row)
        {
            using (var stringWriter = new StringWriter())
            {
                using (var xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings))
                {
                    xmlWriter.WriteStartElement("ROOT");

                    foreach (var customData in row.CustomData)
                    {
                        xmlWriter.WriteStartElement("Data");

                        xmlWriter.WriteAttributeString("Key", customData.Key);
                        xmlWriter.WriteAttributeString("Value", customData.Value);

                        xmlWriter.WriteEndElement(); // Data
                    }

                    xmlWriter.WriteEndElement(); // ROOT
                }

                return stringWriter.ToString();
            }
        }

        public override void Reverse()
        {
            throw new NotImplementedException();
        }
    }
}
