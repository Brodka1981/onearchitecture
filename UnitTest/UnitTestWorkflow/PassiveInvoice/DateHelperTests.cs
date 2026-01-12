using Aruba.Business.ReadModel.Enums;
using Aruba.Workflow.Connectivity.PassiveInvoice.Etl;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow.PassiveInvoice
{
    [TestClass]
    public class DateHelperTests
    {
        #region GetEndDate

        [TestMethod]
        public void GetEndDate_ShouldReturnEndMonth_WhenStartFirst_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 1);
            var endDate = new DateTime(2022, 10, 31);
            var mode = PassiveInvoiceEntryMode.Solare;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnEndMonth_WhenStartMiddle_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 15);
            var endDate = new DateTime(2022, 11, 14);
            var mode = PassiveInvoiceEntryMode.Solare;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnEndMonth_WhenStartEnd_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 31);
            var endDate = new DateTime(2022, 11, 30);
            var mode = PassiveInvoiceEntryMode.Solare;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnEndMonth_WhenStartEnd_AndModeSolare_2()
        {
            // Arrange
            var startDate = new DateTime(2022, 1, 31);
            var endDate = new DateTime(2022, 3, 2);
            var mode = PassiveInvoiceEntryMode.Solare;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnNextMonth_WhenStartFirst_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 1);
            var endDate = new DateTime(2022, 10, 31);
            var mode = PassiveInvoiceEntryMode.Range;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnNextMonth_WhenStartMiddle_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 15);
            var endDate = new DateTime(2022, 11, 14);
            var mode = PassiveInvoiceEntryMode.Range;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnNextMonth_WhenStartEnd_AndNextMonthDayExists_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 9, 30);
            var endDate = new DateTime(2022, 10, 29);
            var mode = PassiveInvoiceEntryMode.Range;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnNextMonth_WhenStartEnd_AndNextMonthDayDoesNotExist_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 31);
            var endDate = new DateTime(2022, 11, 29);
            var mode = PassiveInvoiceEntryMode.Range;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        [TestMethod]
        public void GetEndDate_ShouldReturnNextMonth_WhenStartEnd_AndNextMonthDayDoesNotExist_AndModeRange_2()
        {
            // Arrange
            var startDate = new DateTime(2022, 1, 31);
            var endDate = new DateTime(2022, 2, 27);
            var mode = PassiveInvoiceEntryMode.Range;

            // Act
            var result = DateHelper.GetEndDate(startDate, mode);

            // Assert
            Assert.AreEqual(endDate, result);
        }

        #endregion

        #region GetMonthDayCount

        [TestMethod]
        public void GetMonthDayCount_ShouldReturnDays_WhenStartFirst_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 1);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 31;

            // Act
            var result = DateHelper.GetMonthDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetMonthDayCount_ShouldReturnDays_WhenStartMiddle_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 15);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 31;

            // Act
            var result = DateHelper.GetMonthDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetMonthDayCount_ShouldReturnDays_WhenStartLast_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 31);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 31;

            // Act
            var result = DateHelper.GetMonthDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetMonthDayCount_ShouldReturnDays_WhenStartFirst_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 1);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 31;

            // Act
            var result = DateHelper.GetMonthDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetMonthDayCount_ShouldReturnDays_WhenStartMiddle_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 15);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 31;

            // Act
            var result = DateHelper.GetMonthDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetMonthDayCount_ShouldReturnDays_WhenStartLast_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 31);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 30;

            // Act
            var result = DateHelper.GetMonthDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetMonthDayCount_ShouldReturnDays_WhenStartLast_AndModeRange_2()
        {
            // Arrange
            var startDate = new DateTime(2022, 1, 31);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 28;

            // Act
            var result = DateHelper.GetMonthDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        #endregion

        #region GetYearDayCount

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartFirst_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 1);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 365;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartFirst_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2022, 10, 1);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 365;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsFirstDayOfTheLeapYear_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2024, 1, 1);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 366;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsFirstDayOfTheLeapYear_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2024, 1, 1);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 366;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsMarchDateOfAYearBeforeTheLeapYear_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2023, 3, 3);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 366;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsMarchDateOfAYearBeforeTheLeapYear_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2023, 3, 3);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 366;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsLastDayOfFebruaryOfALeapYear_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2024, 2, 29);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 366;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsLastDayOfFebruaryOfALeapYear_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2024, 2, 29);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 365;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsLastDayOfFebruaryOfANotLeapYear_AndModeSolare()
        {
            // Arrange
            var startDate = new DateTime(2023, 2, 28);
            var mode = PassiveInvoiceEntryMode.Solare;
            var days = 365;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }

        [TestMethod]
        public void GetYearDayCount_ShouldReturnDays_WhenStartIsLastDayOfFebruaryOfANotLeapYear_AndModeRange()
        {
            // Arrange
            var startDate = new DateTime(2023, 2, 28);
            var mode = PassiveInvoiceEntryMode.Range;
            var days = 365;

            // Act
            var result = DateHelper.GetYearDayCount(startDate, mode);

            // Assert
            Assert.AreEqual(days, result);
        }
        #endregion

        //[TestMethod]
        //public void GetEndDate_ShouldReturnNextMonthEndDay_WhenStartEndMonthDay_AndModeRange()
        //{
        //    var startYear = 2022;

        //    for (int startMonth = 1; startMonth <= 12; startMonth++)
        //    {
        //        //var endYear = startYear + (startMonth == 12 ? 1 : 0);
        //        //var endMonth = (startMonth + 1) % 12;

        //        // Arrange
        //        var startDate = new DateTime(startYear, startMonth, DateTime.DaysInMonth(startYear, startMonth));
        //        //var endDate = new DateTime(endYear, endMonth, DateTime.DaysInMonth(endYear, endMonth));
        //        var mode = PassiveInvoiceEntryMode.Range;

        //        // Act
        //        var result = DateHelper.GetEndDate(startDate, mode);

        //        // Assert
        //        //Assert.AreEqual(endDate, result);
        //    }
        //}

        //[TestMethod]
        //public void GetYearDayCount_Test()
        //{
        //    // Arrange
        //    var startDate = new DateTime(2022, 10, 31);
        //    var mode = PassiveInvoiceEntryMode.Range;

        //    // Act
        //    var result = DateHelper.GetYearDayCount(startDate, mode);
        //}

    }
}
