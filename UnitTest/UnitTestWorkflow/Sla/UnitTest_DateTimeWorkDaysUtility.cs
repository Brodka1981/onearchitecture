using Aruba.Workflow.Connectivity.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow.Sla
{
    [TestClass]
    public class UnitTest_DateTimeWorkDaysUtility
    {
        #region GetWorkDays Start Working

        /*
         * Inizio lavorativo, fine stesso giorno; 2/1 -> 2/1 = 0 giorno
         * Inizio lavorativo, fine lavorativo successivo; 2/1 -> 3/1 = 1 giorno
         * Inizio lavorativo, fine lavorativo più di un giorno senza festività in mezzo; 2/1 -> 5/1 = 3 giorni
         * Inizio lavorativo, fine lavorativo più di un giorno con festività in mezzo; 2/1 -> 12/1 = 7 giorni
         * Inizio lavorativo, fine lavorativo più di un giorno con festività in mezzo; 5/1 -> 9/1 = 1 giorni
         * Inizio lavorativo, fine lavorativo più di un giorno con festività in mezzo pt2; 2/1 -> 31/1 = 20 giorni
         * Inizio lavorativo, fine festivo successivo; 5/1 -> 6/1 = 1 giorni
         * Inizio lavorativo, fine festivo più di un giorno; 5/1 -> 8/1 = 1 giorni
         * Inizio lavorativo, fine festivo più di un giorno pt2; 5/1 -> 15/1 = 6 giorni
         * Inizio lavorativo, fine festivo più di un giorno pt3; 5/1 -> 29/1 = 16 giorni
         */

        [TestMethod]
        public void GetWorkDays_ShouldReturnZero_WhenStartWorking_AndEndSameDay()
        {
            var start = new DateTime(2023, 1, 2);
            var end = new DateTime(2023, 1, 2);
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(0, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnOne_WhenStartWorking_AndEndNextDayWorking()
        {
            var start = new DateTime(2023, 1, 2);
            var end = new DateTime(2023, 1, 3);
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(1, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnThree_WhenStartWorking_AndEndThreeDaysLaterWorking_AndNoFestivityBetween()
        {
            var start = new DateTime(2023, 1, 2);
            var end = new DateTime(2023, 1, 5);
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(3, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnSeven_WhenStartWorking_AndEndTenDaysLaterWorking_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 2);
            var end = new DateTime(2023, 1, 12); // Epiphany + Weekend
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(7, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnOne_WhenStartWorking_AndEndDayFourDaysLaterWorking_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 5);
            var end = new DateTime(2023, 1, 9); // Epiphany + Weekend + 1
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(1, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnTwenty_WhenStartWorking_AndEndTwentyNineDaysLaterWorking_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 2);
            var end = new DateTime(2023, 1, 31); // Epiphany + 4 Weekends
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(20, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnOne_WhenStartWorking_AndEndDayNextDayFestivity()
        {
            var start = new DateTime(2023, 1, 5);
            var end = new DateTime(2023, 1, 6); // Epiphany
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(1, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnOne_WhenStartWorking_AndEndDayThreeDaysLaterFestivity_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 5);
            var end = new DateTime(2023, 1, 8); // Epiphany + Weekend
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(1, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnSix_WhenStartWorking_AndEndDayTenDaysLaterFestivity_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 5);
            var end = new DateTime(2023, 1, 15); // Epiphany + 2 Weekends
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(6, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnSixteen_WhenStartWorking_AndEndDayTwentyFourDaysLaterFestivity_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 5);
            var end = new DateTime(2023, 1, 29); // Epiphany + 3 Weekends
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(16, workDays);
        }

        #endregion

        #region GetWorkDays Start Festivity

        /*
         * Inizio festivo, fine stesso giorno; 1/1 -> 1/1 = 0 giorno
         * Inizio festivo, fine lavorativo successivo; 1/1 -> 2/1 = 0 giorno
         * Inizio festivo, fine lavorativo più di un giorno senza festività in mezzo; 1/1 -> 4/1 = 2 giorni
         * Inizio festivo, fine lavorativo più di un giorno con festività in mezzo; 1/1 -> 12/1 = 7 giorni
         * Inizio festivo, fine lavorativo più di un giorno con festività in mezzo pt2; 1/1 -> 31/1 = 20 giorni
         * Inizio festivo, fine festivo successivo; 6/1 -> 7/1 = 0 giorni
         * Inizio festivo, fine festivo più di un giorno; 6/1 -> 8/1 = 0 giorni
         * Inizio festivo, fine festivo più di un giorno pt2; 6/1 -> 15/1 = 5 giorni
         * Inizio festivo, fine festivo più di un giorno pt3; 6/1 -> 29/1 = 15 giorni
         */

        [TestMethod]
        public void GetWorkDays_ShouldReturnZero_WhenStartFestivity_AndEndSameDay()
        {
            var start = new DateTime(2023, 1, 1);
            var end = new DateTime(2023, 1, 1);
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(0, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnZero_WhenStartFestivity_AndEndNextDayWorking()
        {
            var start = new DateTime(2023, 1, 1);
            var end = new DateTime(2023, 1, 2);
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(0, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnTwo_WhenStartFestivity_AndEndThreeDaysLaterWorking_AndNoFestivityBetween()
        {
            var start = new DateTime(2023, 1, 1);
            var end = new DateTime(2023, 1, 4);
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(2, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnSeven_WhenStartFestivity_AndEndElevenDaysLaterWorking_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 1);
            var end = new DateTime(2023, 1, 12); // Epiphany + Weekend
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);
            
            Assert.AreEqual(7, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnTwenty_WhenStartFestivity_AndEndThirtyDaysLaterWorking_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 1);
            var end = new DateTime(2023, 1, 31); // Epiphany + 4 Weekends
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(20, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnZero_WhenStartFestivity_AndEndDayNextDayFestivity()
        {
            var start = new DateTime(2023, 1, 6);
            var end = new DateTime(2023, 1, 7); // Epiphany + Saturday
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(0, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnZero_WhenStartFestivity_AndEndDayTwoDaysLaterFestivity_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 6);
            var end = new DateTime(2023, 1, 8); // Epiphany + Weekend
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(0, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnFive_WhenStartFestivity_AndEndDayNineDaysLaterFestivity_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 6);
            var end = new DateTime(2023, 1, 15); // Epiphany + 2 Weekends
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(5, workDays);
        }

        [TestMethod]
        public void GetWorkDays_ShouldReturnFifteen_WhenStartFestivity_AndEndDayTwentyThreeDaysLaterFestivity_AndFestivityBetween()
        {
            var start = new DateTime(2023, 1, 6);
            var end = new DateTime(2023, 1, 29); // Epiphany + 4 Weekends
            var workDays = DateTimeWorkDaysUtility.GetWorkDaysBetween(start, end);

            Assert.AreEqual(15, workDays);
        }

        #endregion

        #region AddWorkDays

        [TestMethod]
        public void AddWorkDays_ShouldAddOneDay_WhenNoFestivityBetween()
        {
            var start = new DateTime(2023, 1, 2);
            var end = DateTimeWorkDaysUtility.AddWorkDays(start, 1);

            Assert.AreEqual(new DateTime(2023, 1, 3), end);
        }

        [TestMethod]
        public void AddWorkDays_ShouldAddOneDay_WhenFestivityAtStart()
        {
            var start = new DateTime(2023, 1, 1);
            var end = DateTimeWorkDaysUtility.AddWorkDays(start, 1);

            Assert.AreEqual(new DateTime(2023, 1, 2), end);
        }

        [TestMethod]
        public void AddWorkDays_ShouldAddMoreDays_WhenFestivityAtStartAndInBetween()
        {
            var start = new DateTime(2023, 1, 1);
            var end = DateTimeWorkDaysUtility.AddWorkDays(start, 9);

            Assert.AreEqual(new DateTime(2023, 1, 13), end);
        }

        [TestMethod]
        public void AddWorkDays_ShouldAddMoreDays_WhenFestivityInBetween()
        {
            var start = new DateTime(2023, 1, 2);
            var end = DateTimeWorkDaysUtility.AddWorkDays(start, 9);

            Assert.AreEqual(new DateTime(2023, 1, 16), end);
        }

        #endregion
    }
}
