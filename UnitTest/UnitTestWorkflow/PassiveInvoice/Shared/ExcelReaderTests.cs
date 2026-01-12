using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace UnitTestWorkflow.PassiveInvoice.Shared
{
    [TestClass]
    public class ExcelReaderTests
    {
        private readonly List<string> AllColumns = new List<string>
        {
            "Città",
            "Codice Ordine Operatore",
            "Codice ordine OF",
            "ID Risorsa",
            "Tipologia Servizio",
            "Data Attivazione del Servizio",
            "Data Attivazione voce di fatturazione",
            "Data Cessazione voce di fatturazione",
            "Data Cessazione del Servizio",
            "Tipologia apparato",
            "Vertical Operator",
            "Oggetto di fatturazione",
            "Tipo apparato",
            "Promozione",
            "Codice Progetto Speciale",
            "Cluster Promozione",
            "Quantità",
            "Importo (€)"
        };

        [TestMethod]
        public void PrepareReader_ShouldReturnTrue_WhenAllColumnsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            var result = excelReader.PrepareReader();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void PrepareReader_ShouldReturnTrue_WhenMoreColumnsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var columns = new HashSet<string>(AllColumns);
            columns.Remove(columns.First());

            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            var result = excelReader.PrepareReader();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void PrepareReader_ShouldReturnFalse_WhenOneColumnMissing()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var columns = new List<string>(AllColumns);
            columns.Add("Additional column missing in file");

            var excelReader = new ExcelReader(fileContent, columns);

            // Act
            var result = excelReader.PrepareReader();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void PrepareReader_ShouldReturnFalse_WhenAllColumnMissing()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var columns = new List<string>()
            {
                "Abc",
                "Def",
                "Ghi"
            };

            var excelReader = new ExcelReader(fileContent, columns);

            // Act
            var result = excelReader.PrepareReader();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetRowCount_ShouldReturn4_When4RecordsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            excelReader.PrepareReader();
            var result = excelReader.GetRowCount();

            // Assert
            Assert.AreEqual(4, result);
        }

        [TestMethod]
        public void GetRowCount_ShouldReturn0_When0RecordsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns_empty.xlsx");
            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            excelReader.PrepareReader();
            var result = excelReader.GetRowCount();

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void ReadRow_ShouldReturnRow_WhenRecordsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            excelReader.PrepareReader();
            var result = excelReader.ReadRow(0);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(AllColumns.Count, result.Count);
        }

        [TestMethod]
        public void ReadRow_ShouldReturnRow_WhenNoRecordPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns_empty.xlsx");
            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            excelReader.PrepareReader();

            try
            {
                var result = excelReader.ReadRow(0);
            }
            catch
            {
                return;
            }

            // Assert
            Assert.Fail("Record returned without exception");
        }

        [TestMethod]
        public void ReadRow_ShouldReturnCultureDependentDecimal_WhenCultureIsEnglish()
        {
            var culture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;

            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            excelReader.PrepareReader();
            var result = excelReader.ReadRow(1);

            // Assert
            Assert.AreEqual("0.37", result["Importo (€)"]);
        }

        [TestMethod]
        public void ReadRow_ShouldReturnCultureDependentDecimal_WhenCultureIsItalian()
        {
            var culture = CultureInfo.GetCultureInfo("it-IT");
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = culture;

            // Arrange
            var fileContent = TestDataHelper.GetFileContent("excel_all_columns.xlsx");
            var excelReader = new ExcelReader(fileContent, AllColumns);

            // Act
            excelReader.PrepareReader();
            var result = excelReader.ReadRow(1);

            // Assert
            Assert.AreEqual("0,37", result["Importo (€)"]);
        }
    }
}
