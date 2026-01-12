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
    public class OFOpenStreamABVenditaTests
    {
        private readonly List<List<string>> SomeData = new List<List<string>>
        {
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Napoli", "ARU_S7209999D", "5002p00002hx4xfAAA", "OF1EF6JY46KA", "CPE in Vendita", "21-04-2022", "", "10-11-2021", "M304684A0051058", "Contributo Vendita CPE/RG", "1,00" }
        };

        private readonly List<List<string>> SomeDataError = new List<List<string>>
        {
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "", "CPE in Vendita", "2022-04-07", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "prov" }
        };

        private readonly List<List<string>> SomeDataErrorIDRisorsaVuoto = new List<List<string>>
        {
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Napoli", "ARU_S7209999D", "5002p00002hx4xfAAA", "", "CPE in Vendita", "21-04-2022", "", "10-11-2021", "M304684A0051058", "Contributo Vendita CPE/RG", "1,00" }
        };

        private readonly List<List<string>> SomeDataErrorDataStart = new List<List<string>>
        {
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "2022-04-07", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Napoli", "ARU_S7209999D", "5002p00002hx4xfAAA", "OF1EF6JY46KA", "CPE in Vendita", "2022-04-21", "", "10-11-2021", "M304684A0051058", "Contributo Vendita CPE/RG", "1,00" }
        };

        private readonly List<List<string>> SomeDataErrorOggettoDiFatturazione = new List<List<string>>
        {
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "", "1,00" },
            new List<string> { "Napoli", "ARU_S7209999D", "5002p00002hx4xfAAA", "OF1EF6JY46KA", "CPE in Vendita", "21-04-2022", "", "10-11-2021", "M304684A0051058", "", "1,00" }
        };

        private readonly List<List<string>> SomeDataErrorImporto = new List<List<string>>
        {
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "" },
            new List<string> { "Napoli", "ARU_S7209999D", "5002p00002hx4xfAAA", "OF1EF6JY46KA", "CPE in Vendita", "21-04-2022", "", "10-11-2021", "M304684A0051058", "Contributo Vendita CPE/RG", "pippo" }
        };

        private readonly List<List<string>> DataWithUnitPriceLess0 = new List<List<string>>
        {
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "1,00" },
            new List<string> { "Montesilvano", "ARU_S8252568D", "5002p00002hfmftAAA", "OF0RUMCOS6HI", "CPE in Vendita", "07-04-2022", "", "12-03-2022", "N32668430243091", "Contributo Vendita CPE/RG", "-10,00" },
        };


        // Method name: <MethodToTest>_ShouldReturn<What>_When<Condition>

        #region Parse
        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenFileIsOk()
        {
            // Arrange
            var etl = new OFOpenStreamABVendita();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(string.Empty, result.ErrorDescription);
            Assert.AreEqual(SomeData.Count, result.Rows.Count);
            Assert.AreEqual("OF0RUMCOS6HI", result.Rows[0].Normalized.ResourceId);
            Assert.AreEqual("OF1EF6JY46KA", result.Rows[1].Normalized.ResourceId);
            Assert.AreEqual(new DateTime(2022, 4, 7), result.Rows[0].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 4, 21), result.Rows[1].Normalized.PeriodStart.Date);Assert.AreEqual("Contributo Vendita CPE/RG", result.Rows[0].Normalized.Description);
            Assert.AreEqual("Contributo Vendita CPE/RG", result.Rows[1].Normalized.Description);
            Assert.AreEqual(1.00M, result.Rows[0].Normalized.UnitPrice);
            Assert.AreEqual(1.00M, result.Rows[1].Normalized.UnitPrice);
        }

        #endregion

        #region Validate
        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenFileIsOk()
        {
            // Arrange
            var etl = new OFOpenStreamABVendita();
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
            var etl = new OFOpenStreamABVendita();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataError);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(3, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.IdRisorsaVuoto, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoDdMmYyyy, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImportoEuro, result.Errors[2].ErrorCode);
            Assert.AreEqual(SomeDataError.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorIDRisorsaVuoto()
        {
            // Arrange
            var etl = new OFOpenStreamABVendita();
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
            var etl = new OFOpenStreamABVendita();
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
        public void Validate_ShouldReturnError_WhenErrorOggettoDiFatturazione()
        {
            // Arrange
            var etl = new OFOpenStreamABVendita();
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
        public void Validate_ShouldReturnError_WhenErrorImporto()
        {
            // Arrange
            var etl = new OFOpenStreamABVendita();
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

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataWithUnitPriceLess0()
        {
            // Arrange
            var etl = new OFOpenStreamABVendita();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, DataWithUnitPriceLess0);

            // Act
            var result = etl.Parse(null);

            // Assert
            Assert.IsFalse(!result.Rows.Any(r => r.Normalized.UnitPrice < 0));
            Assert.AreEqual(DataWithUnitPriceLess0.Count, result.Rows.Count);
        }

        #endregion
    }
}
