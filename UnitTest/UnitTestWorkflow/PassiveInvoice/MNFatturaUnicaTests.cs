using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using UnitTestWorkflow.PassiveInvoice.Shared;

namespace UnitTestWorkflow.PassiveInvoice
{
    [TestClass]
    public class MNFatturaUnicaTests
    {
        private readonly List<List<string>> SomeData = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "38", "eurocent", "6185", "2984978" }
        };

        private readonly List<List<string>> SomeDataError = new List<List<string>>
        {
             new List<string> { "", "", "", "", "", "", "", "", "", "", "", "" }
        };

        private readonly List<List<string>> SomeDataErrorIDRisorsaVuoto = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "38", "eurocent", "6185", "2984978" }
        };

        private readonly List<List<string>> SomeDataErrorDataStart = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "", "2022-07-01", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "", "2022-07-01", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022/06/01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022/06/01", "2022-07-01", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022/06/01", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "", "2022-07-01", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "", "", "1", "38", "eurocent", "6185", "2984978" }
        };

        private readonly List<List<string>> SomeDataErrorDataEnd = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-06-01", "", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-06-01", "2022/07/01", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-06-01", "01/2022/07", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-06-01", "01-07-2020", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-06-01", "01/07/2020", "1", "38", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV11 Canone mensile numero voip", "39511249", "Periodo: 2022-06-01 / 2022-07-01  Numero: 039511249", "", "2022-07-01", "2022-06-01", "1", "38", "eurocent", "6185", "2984978" }
        };

        private readonly List<List<string>> SomeDataErrorDescrizione = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "50", "eurocent", "6185", "2984978" },
        };

        private readonly List<List<string>> SomeDataErrorQuantita = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "aaa", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "-1", "50", "eurocent", "6185", "2984978" }
        };

        private readonly List<List<string>> SomeDataErrorImporto = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "50", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "aaa", "eurocent", "6185", "2984978" },
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "2022-06-01", "2022-07-01", "1", "-50", "eurocent", "6185", "2984978" }
        };

        private readonly List<List<string>> DataWithUnitPriceLess0 = new List<List<string>>
        {
            new List<string> { "2022-06-01T09:30:22", "RV01 Attivazione numero voip", "39511249", "Numero: 039511249", "", "", "2022-06-01", "1", "-50", "eurocent", "6185", "2984978" },
        };

        #region Parse

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataWithUnitPriceLess0()
        {
            // Arrange
            var etl = new MNFatturaUnica();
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
            var etl = new MNFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(string.Empty, result.ErrorDescription);
            Assert.AreEqual(SomeData.Count, result.Rows.Count);
            Assert.AreEqual("39511249", result.Rows[0].Normalized.ResourceId);
            Assert.AreEqual("39511249", result.Rows[1].Normalized.ResourceId);
            Assert.AreEqual(new DateTime(2022, 6, 1), result.Rows[0].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 6, 1), result.Rows[1].Normalized.PeriodStart.Date);
            Assert.AreEqual(new DateTime(2022, 6, 1), result.Rows[0].Normalized.PeriodEnd.Value.Date);
            Assert.AreEqual(new DateTime(2022, 7, 1), result.Rows[1].Normalized.PeriodEnd.Value.Date);
            Assert.AreEqual("RV01 Attivazione numero voip", result.Rows[0].Normalized.Description);
            Assert.AreEqual("RV11 Canone mensile numero voip", result.Rows[1].Normalized.Description);
            Assert.AreEqual(1, result.Rows[0].Normalized.Quantity);
            Assert.AreEqual(1, result.Rows[1].Normalized.Quantity);
            Assert.AreEqual(0.50M, result.Rows[0].Normalized.UnitPrice);
            Assert.AreEqual(0.38M, result.Rows[1].Normalized.UnitPrice);
        }

        #endregion

        #region Validate
        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenFileIsOk()
        {
            // Arrange
            var etl = new MNFatturaUnica();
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
            var etl = new MNFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataError);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(6, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.RisorsaVuoto, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoYyyyMmDd, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.DescrizioneVuota, result.Errors[2].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[3].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[4].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereImporto, result.Errors[5].ErrorCode);
            Assert.AreEqual(SomeDataError.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorIDRisorsaVuoto()
        {
            // Arrange
            var etl = new MNFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorIDRisorsaVuoto);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.RisorsaVuoto, result.Errors[0].ErrorCode);
            Assert.AreEqual(SomeDataErrorIDRisorsaVuoto.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorDataStart()
        {
            // Arrange
            var etl = new MNFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorDataStart);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(3, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoYyyyMmDd, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoYyyyMmDd, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoYyyyMmDd, result.Errors[2].ErrorCode);
            Assert.AreEqual(SomeDataErrorDataStart.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorDataEnd()
        {
            // Arrange
            var etl = new MNFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorDataEnd);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(5, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiFineCompetenzaFormatoYyyyMmDd, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiFineCompetenzaFormatoYyyyMmDd, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiFineCompetenzaFormatoYyyyMmDd, result.Errors[2].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiFineCompetenzaFormatoYyyyMmDd, result.Errors[3].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.DataDiFineMinoreDellaDataDiInizio, result.Errors[4].ErrorCode);
            Assert.AreEqual(SomeDataErrorDataEnd.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorDescrizione()
        {
            // Arrange
            var etl = new MNFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorDescrizione);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.DescrizioneVuota, result.Errors[0].ErrorCode);
            Assert.AreEqual(SomeDataErrorDescrizione.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorQuantita()
        {
            // Arrange
            var etl = new MNFatturaUnica();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, SomeDataErrorQuantita);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(5, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[2].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[3].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[4].ErrorCode);
            Assert.AreEqual(SomeDataErrorQuantita.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnError_WhenErrorImporto()
        {
            // Arrange
            var etl = new MNFatturaUnica();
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
