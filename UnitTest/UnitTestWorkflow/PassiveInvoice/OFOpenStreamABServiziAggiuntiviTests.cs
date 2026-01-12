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
    public class OFOpenStreamABServiziAggiuntiviTests
    {
        private readonly List<List<string>> SomeData = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_123441462", "5002p00002huBS4AAM", "OF4XCY3E215L", "UBB", "19-04-2022", "19-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" }
        };

        private readonly List<List<string>> SomeDataError = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "", "UBB", "2022-04-04", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "p", "prova" }
        };

        private readonly List<List<string>> SomeDataErrorIDRisorsaVuoto = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_123441462", "5002p00002huBS4AAM", "", "UBB", "19-04-2022", "19-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" }
        };

        private readonly List<List<string>> SomeDataErrorDataStart = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "2022-04-04", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_123441462", "5002p00002huBS4AAM", "OF4XCY3E215L", "UBB", "19-04-2022", "2022-04-19", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" }
        };

        private readonly List<List<string>> SomeDataErrorDataEnd = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "2022-12-31", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_123441462", "5002p00002huBS4AAM", "OF4XCY3E215L", "UBB", "19-04-2022", "19-04-2022", "", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2021", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" }
        };

        private readonly List<List<string>> SomeDataErrorOggettoDiFatturazione = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_123441462", "5002p00002huBS4AAM", "OF4XCY3E215L", "UBB", "19-04-2022", "19-04-2022", "31-12-2022", "", "", "", "", "", "", "", "", "1", "50,00" }
        };

        private readonly List<List<string>> SomeDataErrorQuantita = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_123441462", "5002p00002huBS4AAM", "OF4XCY3E215L", "UBB", "19-04-2022", "19-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "prova", "50,00" }
        };

        private readonly List<List<string>> SomeDataErrorImporto = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "50,00" },
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "" },
            new List<string> { "Castellammare di Stabia", "ARU_123441462", "5002p00002huBS4AAM", "OF4XCY3E215L", "UBB", "19-04-2022", "19-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "pippo" }
        };

        private readonly List<List<string>> DataWithUnitPriceLess0 = new List<List<string>>
        {
            new List<string> { "Castellammare di Stabia", "ARU_122995833", "5002p00002hdUO8AAM", "OF1S4BASXTOS", "UBB", "04-04-2022", "04-04-2022", "31-12-2022", "", "", "", "Contributo estensione impianto", "", "", "", "", "1", "-50,00" },
        };

        // Method name: <MethodToTest>_ShouldReturn<What>_When<Condition>

        #region Parse

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataWithUnitPriceLess0()
        {
            // Arrange
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
            var etl = new OFOpenStreamABServiziAggiuntivi();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(string.Empty, result.ErrorDescription);
            Assert.AreEqual(SomeData.Count, result.Rows.Count);
            Assert.AreEqual("OF1S4BASXTOS", result.Rows[0].Normalized.ResourceId);
            Assert.AreEqual("OF4XCY3E215L", result.Rows[1].Normalized.ResourceId);
            Assert.AreEqual(new DateTime(2022, 4, 4), result.Rows[0].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 4, 19), result.Rows[1].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 12, 31), result.Rows[0].Normalized.PeriodEnd.Value.Date);
            Assert.AreEqual(new DateTime(2022, 12, 31), result.Rows[1].Normalized.PeriodEnd.Value.Date);
            Assert.AreEqual("Contributo estensione impianto", result.Rows[0].Normalized.Description);
            Assert.AreEqual("Contributo estensione impianto", result.Rows[1].Normalized.Description);
            Assert.AreEqual(1, result.Rows[0].Normalized.Quantity);
            Assert.AreEqual(1, result.Rows[1].Normalized.Quantity);
            Assert.AreEqual(50.00M, result.Rows[0].Normalized.UnitPrice);
            Assert.AreEqual(50.00M, result.Rows[1].Normalized.UnitPrice);
        }

        #endregion

        #region Validate


        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenFileIsOk()
        {
            // Arrange
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
            var etl = new OFOpenStreamABServiziAggiuntivi();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataError);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(4, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.IdRisorsaVuoto, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[2].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImportoEuro, result.Errors[3].ErrorCode);
            Assert.AreEqual(SomeDataError.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorIDRisorsaVuoto()
        {
            // Arrange
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
            var etl = new OFOpenStreamABServiziAggiuntivi();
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
