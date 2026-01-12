using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestWorkflow.PassiveInvoice.Shared;

namespace UnitTestWorkflow.PassiveInvoice
{
    [TestClass]
    public class OFOpenStreamABFTTHTests
    {
        private readonly List<List<string>> SomeData = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Firenze","ARU_122303308", "5002p00002guirVAAQ", "OF01CAIQ72JS", "UBB", "20-04-2022", "20-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "5,68" }
        };

        private readonly List<List<string>> SomeDataError = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Palermo", "ARU_112144977", "5002p00002VvStIAAV", "", "UBB", "2021-06-23", "2022-04-01", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "pippo", "pluto" }
        };

        private readonly List<List<string>> SomeDataErrorIDRisorsaVuoto = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Palermo", "ARU_112144977", "5002p00002VvStIAAV", "", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Firenze", "ARU_122303308", "5002p00002guirVAAQ", "", "UBB", "20-04-2022", "20-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "5,68" }
        };

        private readonly List<List<string>> SomeDataErrorDataStart = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "2022-04-01", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Firenze", "ARU_122303308", "5002p00002guirVAAQ", "OF01CAIQ72JS", "UBB", "20-04-2022", "2022-04-20", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "5,68" }
        };

        private readonly List<List<string>> SomeDataErrorDataEnd = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "2022-04-30", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Firenze", "ARU_122303308", "5002p00002guirVAAQ", "OF01CAIQ72JS", "UBB", "20-04-2022", "20-04-2022", "", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "5,68" },
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-03-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" }
        };

        private readonly List<List<string>> SomeDataErrorOggettoDiFatturazione = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "", "", "", "", "", "1", "15,50" },
            new List<string> {"Firenze", "ARU_122303308", "5002p00002guirVAAQ", "OF01CAIQ72JS", "UBB", "20-04-2022", "20-04-2022", "30-04-2022", "", "", "OF", "", "", "", "", "", "1", "5,68" }
        };

        private readonly List<List<string>> SomeDataErrorQuantita = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "marco", "15,50" },
            new List<string> {"Firenze", "ARU_122303308", "5002p00002guirVAAQ", "OF01CAIQ72JS", "UBB", "20-04-2022", "20-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "pippo", "5,68" }
        };

        private readonly List<List<string>> SomeDataErrorImporto = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "15,50" },
            new List<string> {"Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "pluto" },
            new List<string> {"Firenze", "ARU_122303308", "5002p00002guirVAAQ", "OF01CAIQ72JS", "UBB", "20-04-2022", "20-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "" }
        };

        private readonly List<List<string>> DataWithUnitPriceLess0 = new List<List<string>>
        {
            new List<string> { "Palermo", "ARU_112144977", "5002p00002VvStIAAV", "OF003DI54IUV", "UBB", "23-06-2021", "01-04-2022", "30-04-2022", "", "", "OF", "Canone Openstream_1000_300", "", "", "", "", "1", "-15,50" }
        };


        // Method name: <MethodToTest>_ShouldReturn<What>_When<Condition>

        #region Parse

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataWithUnitPriceLess0()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, DataWithUnitPriceLess0);

            // Act
            var result = etl.Parse(null);

            // Assert
            Assert.IsFalse(!result.Rows.Any(r => r.Normalized.UnitPrice < 0));
            Assert.AreEqual(DataWithUnitPriceLess0.Count, result.Rows.Count);
        }

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenFileIsOk()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(string.Empty, result.ErrorDescription);
            Assert.AreEqual(SomeData.Count, result.Rows.Count);
            Assert.AreEqual("OF003DI54IUV", result.Rows[0].Normalized.ResourceId);
            Assert.AreEqual("OF01CAIQ72JS", result.Rows[1].Normalized.ResourceId);
            Assert.AreEqual(new DateTime(2022, 4, 1), result.Rows[0].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 4, 20), result.Rows[1].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 4, 30), result.Rows[0].Normalized.PeriodEnd.Value.Date);
            Assert.AreEqual(new DateTime(2022, 4, 30), result.Rows[1].Normalized.PeriodEnd.Value.Date); 
            Assert.AreEqual("Canone Openstream_1000_300", result.Rows[0].Normalized.Description);
            Assert.AreEqual("Canone Openstream_1000_300", result.Rows[1].Normalized.Description);
            Assert.AreEqual(1, result.Rows[0].Normalized.Quantity);
            Assert.AreEqual(1, result.Rows[1].Normalized.Quantity);
            Assert.AreEqual(15.50M, result.Rows[0].Normalized.UnitPrice);
            Assert.AreEqual(5.68M, result.Rows[1].Normalized.UnitPrice);
        }

        #endregion

        #region Validate
        [TestMethod]

        public void Validate_ShouldReturnSuccess_WhenFileIsOk()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeData);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsFileValid);
            Assert.AreEqual(0, result.Errors.Count);
            Assert.AreEqual(SomeData.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenFileIsNotValid()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataError);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(5, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.IdRisorsaVuoto, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoDdMmYyyy, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[2].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[3].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImportoEuro, result.Errors[4].ErrorCode);
            Assert.AreEqual(SomeDataError.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorIDRisorsaVuoto()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorIDRisorsaVuoto);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.IdRisorsaVuoto, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.IdRisorsaVuoto, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataErrorIDRisorsaVuoto.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorDataStart()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorDataStart);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoDdMmYyyy, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoDdMmYyyy, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataErrorDataStart.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorDataEnd()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorDataEnd);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiFineCompetenzaFormatoDdMmYyyy, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.DataDiFineMinoreDellaDataDiInizio, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataErrorDataEnd.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorOggettoDiFatturazione()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorOggettoDiFatturazione);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.OggettoDiFatturazioneVuoto, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.OggettoDiFatturazioneVuoto, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataErrorOggettoDiFatturazione.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorQuantita()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorQuantita);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(4, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[2].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[3].ErrorCode);
            Assert.AreEqual(SomeDataErrorQuantita.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorImporto()
        {
            // Arrange
            var etl = new OFOpenStreamABFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorImporto);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImportoEuro, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImportoEuro, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataErrorImporto.Count, result.TotalLines);
        }
        #endregion
    }
}
