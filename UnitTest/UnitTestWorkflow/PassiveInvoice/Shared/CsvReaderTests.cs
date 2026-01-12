using Aruba.Workflow.Connectivity.PassiveInvoice.Etl.Shared;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestWorkflow.PassiveInvoice.Shared
{
    [TestClass]
    public class CsvReaderTests
    {
        private readonly List<string> AllColumns = new List<string>
        {
            "Numero Fattura",
            "ID Logico",
            "ID E2E",
            "Codice Protocollo",
            "Codice Riga Ordine",
            "Codice Componente",
            "C/O Sede",
            "Sede A",
            "Sede B",
            "Sezione",
            "Descrizione",
            "Da",
            "A",
            "Tipologia Spesa",
            "Importo",
            "ID Macro Area",
            "Descrizione Macro Area",
            "Tipo Area",
            "Numero Clienti extra MCC",
            "Numero Clienti extra area LD",
            "Data attivazione linea",
            "ID Richiesta OLO"
        };


        [TestMethod]
        public void PrepareReader_ShouldReturnTrue_WhenAllColumnsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns.csv");
            var csvReader = new CsvReader(fileContent, AllColumns);

            // Act
            var result = csvReader.PrepareReader();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void PrepareReader_ShouldReturnTrue_WhenMoreColumnsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns.csv");
            var columns = new HashSet<string>(AllColumns);
            columns.Remove(columns.First());

            var csvReader = new CsvReader(fileContent, AllColumns);

            // Act
            var result = csvReader.PrepareReader();

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void PrepareReader_ShouldReturnFalse_WhenOneColumnMissing()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns.csv");
            var columns = new List<string>(AllColumns);
            columns.Add("Additional column missing in file");

            var csvReader = new CsvReader(fileContent, columns);

            // Act
            var result = csvReader.PrepareReader();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void PrepareReader_ShouldReturnFalse_WhenAllColumnMissing()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns.csv");
            var columns = new List<string>()
            {
                "Abc",
                "Def",
                "Ghi"
            };

            var csvReader = new CsvReader(fileContent, columns);

            // Act
            var result = csvReader.PrepareReader();

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GetRowCount_ShouldReturn4_When4RecordsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns.csv");
            var csvReader = new CsvReader(fileContent, AllColumns);

            // Act
            csvReader.PrepareReader();
            var result = csvReader.GetRowCount();

            // Assert
            Assert.AreEqual(4, result);
        }

        [TestMethod]
        public void GetRowCount_ShouldReturn0_When0RecordsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns_empty.csv");
            var csvReader = new CsvReader(fileContent, AllColumns);

            // Act
            csvReader.PrepareReader();
            var result = csvReader.GetRowCount();

            // Assert
            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void ReadRow_ShouldReturnRow_WhenRecordsPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns.csv");
            var csvReader = new CsvReader(fileContent, AllColumns);

            // Act
            csvReader.PrepareReader();
            var result = csvReader.ReadRow(0);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(AllColumns.Count, result.Count);
        }

        [TestMethod]
        public void ReadRow_ShouldReturnRow_WhenNoRecordPresent()
        {
            // Arrange
            var fileContent = TestDataHelper.GetFileContent("csv_all_columns_empty.csv");
            var csvReader = new CsvReader(fileContent, AllColumns);

            // Act
            csvReader.PrepareReader();

            try
            {
                var result = csvReader.ReadRow(0);
            }
            catch
            {
                return;
            }

            // Assert
            Assert.Fail("Record returned without exception");
        }

    }
}
