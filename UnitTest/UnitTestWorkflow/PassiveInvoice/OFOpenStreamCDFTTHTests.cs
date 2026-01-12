using Aruba.Business.DTO.Enums;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Implementations;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestWorkflow.PassiveInvoice.Shared;

namespace UnitTestWorkflow.PassiveInvoice
{
    [TestClass]
    public class OFOpenStreamCDFTTHTests
    {
        #region ValidationDataTests

        private const string VALUE_TO_REPLACE = "VALUE_TO_REPLACE";

        private readonly List<List<string>> OkData = new List<List<string>>
        {
            new List<string> { "Test1", "Test2", "Test3",   "Test4", "Test5",  "14-04-2022",   "15-04-2022", "16-04-2022", "15-04-2022", "Test6", "", "Test7",   "Test8",  "", "", "", "1", "20,00" },
            new List<string> { "Test9", "Test10", "Test11",   "Test12", "Test13",  "17-04-2022",   "17-04-2022", "18-04-2022", "15-04-2022", "Test14", "", "Test15",   "Test16",  "", "", "", "1", "20,00" },
            new List<string> { "Test17", "Test18", "Test19",   "Test20", "Test21",  "20-04-2022",   "19-04-2022", "20-04-2022", "15-04-2022", "Test22", "", "Test23",   "Test24",  "", "", "", "1", "20,00" }
        };

        private readonly List<List<string>> MissingColumns = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "", "15-04-2022", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "15-04-2022",   "15-04-2022",   "", "15-04-2022", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test",   "Test", "Test",  "22-04-2022",   "22-04-2022",   "", "15-04-2022", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" }
        };

        private readonly List<List<string>> MissingDataCodiceIDRisorsa = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "", "Test",  "15-04-2022",   "15-04-2022",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
        };

        private readonly List<List<string>> MissingDataDataAttivazioneFatturazione = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "15-04-2022",   "",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
        };

        private readonly List<List<string>> MissingDataOggettoFatturazione = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "15-04-2022",   "15-04-2022",   "", "", "", "Test", "",   "Test",  "", "", "", "1", "20,00" },
        };

        private readonly List<List<string>> MissingDataQuantita = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "15-04-2022",   "15-04-2022",   "", "", "", "Test", "Test",   "Test",  "", "", "", "", "20,00" },

        };

        private readonly List<List<string>> WrongDataFromatDataAttivazioneFatturazione = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test", "15-04-2022", VALUE_TO_REPLACE,   "", "", "", "Test", "Test",   "Test",  "", "", "", "1", "20,00" }
        };

        private readonly List<List<string>> WrongDataFromatDataCessazioneFatturazione = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test", "11-04-2022", "14-04-2022", VALUE_TO_REPLACE, "", "", "Test", "Test",   "Test",  "", "", "", "1", "20,00" }
        };

        private readonly List<List<string>> WrongDataDataCessazioneFatturazioneLessDataAttivazioneFatturazione = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022",   "15-04-2022", "", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test", "15-04-2022", "14-04-2022", "13-04-2022", "", "", "Test", "Test",   "Test",  "", "", "", "1", "20,00" }
        };

        private readonly List<List<string>> DataWithUnitPriceLess0 = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022", "20-04-2022", "20-04-2022", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test", "15-04-2022", "15-04-2022", "20-04-2022", "20-04-2022", "Test", "", "Test",   "Test",  "", "", "", "1", "-20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022", "20-04-2022", "20-04-2022", "Test", "", "Test",   "Test",  "", "", "", "1", "aaa" },
        };

        private readonly List<List<string>> WrongDataQuantityLess0 = new List<List<string>>
        {
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022", "20-04-2022", "20-04-2022", "Test", "", "Test",   "Test",  "", "", "", "1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test", "15-04-2022", "15-04-2022", "20-04-2022",  "20-04-2022", "Test", "", "Test",   "Test",  "", "", "", "-1", "20,00" },
            new List<string> { "Test", "Test", "Test",   "Test", "Test",  "14-04-2022",   "14-04-2022", "20-04-2022", "20-04-2022", "Test", "", "Test",   "Test",  "", "", "", "aaa", "20,00" },
        };

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenOkData()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, OkData);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsTrue(result.IsFileValid);
            Assert.AreEqual(0, result.Errors.Count, "Mancano delle colonne");
            Assert.AreEqual(OkData.Count, result.TotalLines);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenMissingColumns()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingColumns);

            // Act
            var result = new ValidateResult();
            try
            {
                result = etl.Validate(null);
            }
            catch (ArgumentOutOfRangeException)
            {
                Assert.IsFalse(result.IsFileValid, "Mancano delle colonne");

                return;
            }

            Assert.IsTrue(false);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenMissingDataCodiceIDRisorsa()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingDataCodiceIDRisorsa);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(MissingDataCodiceIDRisorsa.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.IdRisorsaVuoto, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenMissingDataDataAttivazioneFatturazione()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();

            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingDataDataAttivazioneFatturazione);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(MissingDataDataAttivazioneFatturazione.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataDiInizioCompetenzaFormatoDdMmYyyy, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenMissingDataOggettoFatturazione()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingDataOggettoFatturazione);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(MissingDataOggettoFatturazione.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.OggettoDiFatturazioneVuoto, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenMissingDataQuantita()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingDataQuantita);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(MissingDataQuantita.Count, result.TotalLines);
            Assert.AreEqual(2, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[1].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenWrongDataFormatDataAttivazioneFatturazione()
        {
            var date = new List<string>
            {
                "01-01-999999999",
                "35-01-2000",
                "35-35-2000",
                "01-35-2000",
                "2000-01-01",
                "2000-35-01",
                "2000-01-35",
                "2000-35-35",
                "01/01/2000",
            };

            // Arrange
            var etl = new OFOpenStreamCDFTTH();

            var fail = false;
            foreach (var d in date)
            {
                var testData = WrongDataFromatDataAttivazioneFatturazione.Select(list => list.Select(e =>
                   (e == VALUE_TO_REPLACE) ? d : e).ToList()
                   ).ToList();

                etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, testData);

                // Act
                var result = etl.Validate(null).IsFileValid;

                if (result)
                {
                    fail = true;
                    break;
                }
            }

            if (fail)
            {
                Assert.Fail();
                return;
            }

            Assert.IsTrue(true);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenWrongDataFromatDataCessazioneFatturazione()
        {
            var date = new List<string>
            {
                "01-01-999999999",
                "35-01-2000",
                "35-35-2000",
                "01-35-2000",
                "2000-01-01",
                "2000-35-01",
                "2000-01-35",
                "2000-35-35",
                "01/01/2000",
            };

            // Arrange
            var etl = new OFOpenStreamCDFTTH();

            var fail = false;
            foreach (var d in date)
            {
                var testData = WrongDataFromatDataCessazioneFatturazione.Select(list => list.Select(e =>
                   (e == VALUE_TO_REPLACE) ? d : e).ToList()
                   ).ToList();

                etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, testData);

                // Act
                var result = etl.Validate(null).IsFileValid;

                if (result)
                {
                    fail = true;
                    break;
                }
            }

            if (fail)
            {
                Assert.Fail();
                return;
            }

            Assert.IsTrue(true);
        }


        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenAlmostOneDataCessazioneVoceDiFatturazioneLessDataAttivazioneVoceDiFatturazione()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, WrongDataDataCessazioneFatturazioneLessDataAttivazioneFatturazione);

            // Act
            var result = etl.Validate(null); // Content mocked

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(WrongDataDataCessazioneFatturazioneLessDataAttivazioneFatturazione.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.DataDiFineMinoreDellaDataDiInizio, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenDataWithUnitPriceLess0()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, DataWithUnitPriceLess0);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(DataWithUnitPriceLess0.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereImporto, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenWrongDataQuantityLess0()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, WrongDataQuantityLess0);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(WrongDataQuantityLess0.Count, result.TotalLines);
            Assert.AreEqual(3, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[0].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaQuantità, result.Errors[1].ErrorCode);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.QuantitàNonValida, result.Errors[2].ErrorCode);
        }

        #endregion

        #region ParsingDataTests

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataIsOk()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, OkData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("", result.ErrorDescription);
            Assert.AreEqual(OkData.Count, result.Rows.Count);

            Assert.AreEqual("Test4", result.Rows[0].Normalized.ResourceId);
            Assert.AreEqual("Test12", result.Rows[1].Normalized.ResourceId);
            Assert.AreEqual("Test20", result.Rows[2].Normalized.ResourceId);

            var date = new DateTime(2022, 4, 15);
            Assert.AreEqual(date, result.Rows[0].Normalized.PeriodStart.Date);

            date = new DateTime(2022, 4, 17);
            Assert.AreEqual(date, result.Rows[1].Normalized.PeriodStart.Date);

            date = new DateTime(2022, 4, 19);
            Assert.AreEqual(date, result.Rows[2].Normalized.PeriodStart.Date);

            Assert.AreEqual("Test7", result.Rows[0].Normalized.Description);
            Assert.AreEqual("Test15", result.Rows[1].Normalized.Description);
            Assert.AreEqual("Test23", result.Rows[2].Normalized.Description);

            Assert.AreEqual(20M, result.Rows[0].Normalized.UnitPrice);
            Assert.AreEqual(20M, result.Rows[1].Normalized.UnitPrice);
            Assert.AreEqual(20M, result.Rows[2].Normalized.UnitPrice);
        }

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenAllDataCessazioneVoceDiFatturazioneNotLessDataAttivazioneVoceDiFatturazione()
        {
            // Arrange
            var etl = new OFOpenStreamCDFTTH();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, OkData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.IsTrue(result.ErrorDescription == string.Empty);
            Assert.AreEqual(OkData.Count, result.Rows.Count);
        }

        #endregion
    }
}
