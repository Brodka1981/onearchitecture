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
    public class OFOpenStreamCDAssuranceTests
    {
        #region ValidationDataTests

        private const string VALUE_TO_REPLACE = "VALUE_TO_REPLACE";

        private readonly List<List<string>> OkData = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test7", "Test8", "Test9", "Test10", "21/10/2020", "Test11", "Test12", "Test13", "", "", "", "70,00" },
            new List<string>{ "Test14", "Test15", "Test16", "Test17", "22/10/2020", "Test18", "Test19", "Test20", "", "", "", "25,00" }
        };

        private readonly List<List<string>> MissingColumns = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "", "Test", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "22/11/2021", "Test", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "", "70,00" },
            new List<string>{ "Test", "Test", "24/11/2021", "Test", "Test", "Test", "", "", "", "25,00" }

        };

        private readonly List<List<string>> MissingDataNumeroTT = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "", "Test", "", "", "", "35,00" },
            new List<string>{ "", "Test", "Test", "Test", "22/11/2021", "Test", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "", "70,00" }
        };

        private readonly List<List<string>> MissingDataCodiceComunicazioneOLO = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "", "Test", "", "", "", "35,00" },
            new List<string>{ "Test", "", "Test", "Test", "22/11/2021", "Test", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "", "70,00" }
        };

        private readonly List<List<string>> MissingDataCodiceOggettoDiFatturazione = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "", "Test", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "", "Test", "22/11/2021", "Test", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "", "70,00" }
        };

        private readonly List<List<string>> MissingDataCodiceIDRisorsa = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "", "Test", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "", "22/11/2021", "Test", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "", "70,00" }
        };

        private readonly List<List<string>> MissingDataCodiceDataIntervento = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "", "Test", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "", "Test", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "", "70,00" }
        };

        private readonly List<List<string>> MissingDataContributoUnaTantum = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "Test", "Test", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "22/11/2021", "", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "",  "" }
        };

        private readonly List<List<string>> WrongDataFormatDateIntervento = new List<List<string>>
        {
            new List<string>{ "Test1", "Test2", "Test3", "Test4", "20/10/2020", "Test5", "", "Test6", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", "06/10/2021", "Test", "Test", "Test", "", "", "", "35,00" },
            new List<string>{ "Test", "Test", "Test", "Test", VALUE_TO_REPLACE, "", "Intervento a Vuoto on Field - Assurance", "Test", "", "", "",  "70,00" }
        };

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenOkData()
        {
            // Arrange
            var etl = new OFOpenStreamCDAssurance();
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
            var etl = new OFOpenStreamCDAssurance();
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
        public void Validate_ShouldReturnSuccess_WhenMissingDataCodiceOggettoDiFatturazione()
        {
            // Arrange
            var etl = new OFOpenStreamCDAssurance();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingDataCodiceOggettoDiFatturazione);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(MissingDataCodiceOggettoDiFatturazione.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.OggettoDiFatturazioneVuoto, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenMissingDataCodiceIDRisorsa()
        {
            // Arrange
            var etl = new OFOpenStreamCDAssurance();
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
        public void Validate_ShouldReturnSuccess_WhenMissingDataCodiceDataIntervento()
        {
            // Arrange
            var etl = new OFOpenStreamCDAssurance();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingDataCodiceDataIntervento);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(MissingDataCodiceDataIntervento.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ImpossibileLeggereLaDataIntervento, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenMissingDataContributoUnaTantum()
        {
            // Arrange
            var etl = new OFOpenStreamCDAssurance();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, MissingDataContributoUnaTantum);

            // Act
            var result = etl.Validate(null);

            // Assert
            Assert.IsFalse(result.IsFileValid);
            Assert.AreEqual(MissingDataContributoUnaTantum.Count, result.TotalLines);
            Assert.AreEqual(1, result.Errors.Count);
            Assert.AreEqual(PassiveInvoiceEtlErrorMessages.ContributoUnaTantumFormatoErrato, result.Errors[0].ErrorCode);
        }

        [TestMethod]
        public void Validate_ShouldReturnSuccess_WhenWrongDataFormatDateIntervento()
        {
            var date = new List<string>
            {
                "01/01/999999999",
                "35/01/2000",
                "35/35/2000",
                "01/35/2000",
                "2000/01/01",
                "2000/35/01",
                "2000/01/35",
                "2000/35/35",
                "01-01-2000",
                ""
            };

            // Arrange
            var etl = new OFOpenStreamCDAssurance();

            var fail = false;
            foreach (var d in date)
            {
                var testData = WrongDataFormatDateIntervento.Select(list => list.Select(e =>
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

        #endregion

        #region ParsingDataTests

        private readonly List<List<string>> DataWithUnitPriceLess0 = new List<List<string>>
        {
            new List<string> { "test", "test", "test", "test", "06/10/2021", "test", "", "test", "", "", "", "35,00"},
            new List<string> { "test", "test", "test", "test", "22/11/2021", "test", "Intervento a Vuoto on Field - Assurance", "test", "", "", "", "-70,00"}
        };

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataIsOk()
        {
            // Arrange
            var etl = new OFOpenStreamCDAssurance();
            etl.tableReaderFactory = _ => new TableReaderMock(etl.columnNames, OkData);

            // Act
            var result = etl.Parse(null); // Content mocked

            // Assert
            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual("", result.ErrorDescription);
            Assert.AreEqual(OkData.Count, result.Rows.Count);

            Assert.AreEqual("Test4", result.Rows[0].Normalized.ResourceId);
            Assert.AreEqual("Test10", result.Rows[1].Normalized.ResourceId);
            Assert.AreEqual("Test17", result.Rows[2].Normalized.ResourceId);

            var date = new DateTime(2020, 10, 20);
            Assert.AreEqual(date, result.Rows[0].Normalized.PeriodStart.Date);

            date = new DateTime(2020, 10, 21);
            Assert.AreEqual(date, result.Rows[1].Normalized.PeriodStart.Date);

            date = new DateTime(2020, 10, 22);
            Assert.AreEqual(date, result.Rows[2].Normalized.PeriodStart.Date);

            var GetDescription = new Func<int, string>((pos) => { 
                var descNoIav = $"{result.Rows[pos].CustomData["Oggetto di fatturazione"]}|{result.Rows[pos].CustomData["Attività eseguita"]}|{result.Rows[pos].CustomData["Causale Chiusura"]}|{result.Rows[pos].CustomData["Tipologia intervento"]}";
                var descIav = $"{result.Rows[pos].CustomData["Oggetto di fatturazione"]}|{result.Rows[pos].CustomData["Codice IAV"]}|{result.Rows[pos].CustomData["Descrizione IAV"]}|{result.Rows[pos].CustomData["PIN IAV"]}";

                return (string.IsNullOrEmpty(result.Rows[pos].CustomData["Codice IAV"])) ? descNoIav : descIav;

            });

            Assert.AreEqual(GetDescription(0), result.Rows[0].Normalized.Description);
            Assert.AreEqual(GetDescription(1), result.Rows[1].Normalized.Description);
            Assert.AreEqual(GetDescription(2), result.Rows[2].Normalized.Description);

            Assert.AreEqual(35M, result.Rows[0].Normalized.UnitPrice);
            Assert.AreEqual(70M, result.Rows[1].Normalized.UnitPrice);
            Assert.AreEqual(25M, result.Rows[2].Normalized.UnitPrice);
        }

        [TestMethod]
        public void Parse_ShouldReturnSuccess_WhenDataWithUnitPriceLess0()
        {
            // Arrange
            var etl = new OFOpenStreamCDAssurance();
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
