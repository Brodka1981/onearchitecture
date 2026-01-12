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
    public class FWFatturaUnicaTests
    {
        private readonly List<List<string>> SomeData = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F19", "Mario Rossi", "VIALE DEI PINI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Contributo", "14/03/2022", "30/03/2022", "Contributo", "€ 60,00", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> SomeDataError = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "2022/04/01", "30/04/2022", "Canone", "", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> SomeDataIDE2EEmpty = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F19", "Mario Rossi", "VIALE DEI PINI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Contributo", "14/03/2022", "30/03/2022", "Contributo", "€ 60,00", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> SomeDataErrorDataStart = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "2022/04/01", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F19", "Mario Rossi", "VIALE DEI PINI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Contributo", "2022/03/14", "30/03/2022", "Contributo", "€ 60,00", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> SomeDataErrorDataEnd = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F19", "Mario Rossi", "VIALE DEI PINI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Contributo", "14/03/2022", "30/2022/03", "Contributo", "€ 60,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/03/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> SomeDataErrorDescrizioneVuota = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F19", "Mario Rossi", "VIALE DEI PINI,28 FIRENZE (FI)", "", "E2C", "", "14/03/2022", "30/03/2022", "Contributo", "€ 60,00", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> SomeDataErrorImporto = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ 1,00", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", " ", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F19", "Mario Rossi", "VIALE DEI PINI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Contributo", "14/03/2022", "30/03/2022", "Contributo", "pippo", "", "", "", "", "", "", "" },
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F19", "Mario Rossi", "VIALE DEI PINI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Contributo", "14/03/2022", "30/03/2022", "Contributo", "€ 0,00", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> DataWithUnitPriceLess0 = new List<List<string>>
        {
            new List<string> { "WS00001371", "", "FWB_ARB_0001308335", "ARU_Test7-FTTC", "1-2405EIQ", "1-2405F10",  "Mario Bianchi", "VIALE GIACOMO MATTEOTTI,28 FIRENZE (FI)", "", "E2C", "E2C - CPE Fastweb in comodato d'uso gratuito - Canone", "01/04/2022", "30/04/2022", "Canone", "€ -1,00", "", "", "", "", "", "", "" },
        };

        #region Parse

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataWithUnitPriceLess0()
        {
            // Arrange
            var etl = new FWFatturaUnica();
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
            var etl = new FWFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(string.Empty, result.ErrorDescription);
            Assert.AreEqual(SomeData.Count, result.Rows.Count);
            Assert.AreEqual("FWB_ARB_0001308335", result.Rows[0].Normalized.ResourceId);
            Assert.AreEqual("FWB_ARB_0001308335", result.Rows[1].Normalized.ResourceId);
            Assert.AreEqual(new DateTime(2022, 4, 1), result.Rows[0].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 3, 14), result.Rows[1].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 4, 30), result.Rows[0].Normalized.PeriodEnd.Value.Date);
            Assert.AreEqual(new DateTime(2022, 3, 30), result.Rows[1].Normalized.PeriodEnd.Value.Date);
            Assert.AreEqual("E2C - CPE Fastweb in comodato d'uso gratuito - Canone", result.Rows[0].Normalized.Description);
            Assert.AreEqual("E2C - CPE Fastweb in comodato d'uso gratuito - Contributo", result.Rows[1].Normalized.Description);
            Assert.AreEqual(1.0M, result.Rows[0].Normalized.UnitPrice);
            Assert.AreEqual(60.0M, result.Rows[1].Normalized.UnitPrice);
        }

        #endregion

        #region Validate
        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenFileIsOk()
        {
            // Arrange
            var etl = new FWFatturaUnica();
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
            var etl = new FWFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataError);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoDdMmYyyy, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereImporto, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataError.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenIDE2EIsEmpty()
        {
            // Arrange
            var etl = new FWFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataIDE2EEmpty);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsFileValid);
            Assert.AreEqual(0, result.Errors.Count);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorDataStart()
        {
            // Arrange
            var etl = new FWFatturaUnica();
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
            var etl = new FWFatturaUnica();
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
        public void Validate_ShouldReturnError_WhenErrorDescrizioneVuota()
        {
            // Arrange
            var etl = new FWFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorDescrizioneVuota);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.DescrizioneVuota, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.DescrizioneVuota, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataErrorDescrizioneVuota.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorImporto()
        {
            // Arrange
            var etl = new FWFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorImporto);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereImporto, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereImporto, result.Errors[1].ErrorCode);
            Assert.AreEqual(SomeDataErrorImporto.Count, result.TotalLines);
        }
        #endregion
    }
}
