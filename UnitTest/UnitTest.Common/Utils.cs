using Aruba;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTest.Common
{
    [TestClass]
    public class Utils
    {
        public static string RandomString(int length)
        {
            System.Threading.Thread.Sleep(1);
            Random random = new Random((int)DateTime.Now.Ticks);
            String randomString = "";

            for (int i = 0; i < length; i++)
            {
                randomString += (char)random.Next(97, 123);
            }

            return randomString;
        }

        public static int RandomNumber(int length = 9)
        {
            if (length > 9) throw new ArgumentException("Parameter lunghezza max value is 9");

            System.Threading.Thread.Sleep(1);
            Random random = new Random((int)DateTime.Now.Ticks);
            String randomString = "";

            for (int i = 0; i < length; i++)
            {
                randomString += (char)random.Next(48, 58);
            }

            return Convert.ToInt32(randomString);
        }

        [TestMethod]
        public void GetMounthDifferenceDefect()
        {
            CheckMounthDifferenceDefect(new DateTime(2017, 3, 31), new DateTime(2017, 4, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 4, 30), new DateTime(2017, 6, 30), 2);
            CheckMounthDifferenceDefect(new DateTime(2017, 1, 31), new DateTime(2017, 2, 28), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 1), new DateTime(2017, 6, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 2, 1), new DateTime(2017, 3, 31), 1);
            CheckMounthDifferenceDefect(new DateTime(2016, 2, 29), new DateTime(2017, 2, 28), 12);
            CheckMounthDifferenceDefect(new DateTime(2016, 2, 29), new DateTime(2020, 2, 29), 48);
            CheckMounthDifferenceDefect(new DateTime(2016, 1, 31), new DateTime(2017, 2, 28), 13);
            CheckMounthDifferenceDefect(new DateTime(2016, 1, 31), new DateTime(2020, 2, 29), 49);
            CheckMounthDifferenceDefect(new DateTime(2016, 2, 1), new DateTime(2017, 2, 28), 12);
            CheckMounthDifferenceDefect(new DateTime(2016, 2, 1), new DateTime(2020, 2, 29), 48);
            CheckMounthDifferenceDefect(new DateTime(2017, 7, 31), new DateTime(2017, 8, 31), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 7, 31), new DateTime(2017, 8, 30), 0);
            CheckMounthDifferenceDefect(new DateTime(2017, 7, 30), new DateTime(2017, 8, 31), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 12, 31), new DateTime(2018, 1, 31), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 12, 31), new DateTime(2018, 1, 30), 0);
            CheckMounthDifferenceDefect(new DateTime(2017, 12, 30), new DateTime(2018, 1, 31), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 2, 28), new DateTime(2017, 3, 31), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 1, 30), new DateTime(2017, 2, 28), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 15), new DateTime(2017, 6, 15), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 16), new DateTime(2017, 6, 15), 0);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 14), new DateTime(2017, 6, 15), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 1), new DateTime(2017, 5, 31), 0);
            CheckMounthDifferenceDefect(new DateTime(2017, 1, 29), new DateTime(2017, 2, 28), 1);


            CheckMounthDifferenceDefect(new DateTime(2017, 5, 30), new DateTime(2017, 6, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 31), new DateTime(2017, 6, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 6, 30), new DateTime(2017, 7, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 6, 30), new DateTime(2017, 7, 31), 1);

            CheckMounthDifferenceDefect(new DateTime(2017, 5, 30), new DateTime(2017, 6, 29), 0);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 31), new DateTime(2017, 6, 29), 0);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 30), new DateTime(2017, 6, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 30), new DateTime(2017, 6, 29), 0);

            CheckMounthDifferenceDefect(new DateTime(2017, 6, 29), new DateTime(2017, 7, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 6, 30), new DateTime(2017, 7, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 6, 29), new DateTime(2017, 7, 31), 1);


            CheckMounthDifferenceDefect(new DateTime(2017, 4, 29), new DateTime(2017, 6, 29), 2);
            CheckMounthDifferenceDefect(new DateTime(2017, 4, 30), new DateTime(2017, 6, 29), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 4, 29), new DateTime(2017, 6, 30), 2);
            CheckMounthDifferenceDefect(new DateTime(2017, 4, 30), new DateTime(2017, 6, 30), 2);

            CheckMounthDifferenceDefect(new DateTime(2017, 5, 30), new DateTime(2017, 7, 30), 2);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 31), new DateTime(2017, 7, 30), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 30), new DateTime(2017, 7, 31), 2);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 31), new DateTime(2017, 7, 31), 2);

            CheckMounthDifferenceDefect(new DateTime(2017, 5, 16), new DateTime(2017, 6, 16), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 6, 16), new DateTime(2017, 7, 16), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 15), new DateTime(2017, 6, 16), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 6, 15), new DateTime(2017, 7, 16), 1);
            CheckMounthDifferenceDefect(new DateTime(2017, 5, 16), new DateTime(2017, 6, 15), 0);
            CheckMounthDifferenceDefect(new DateTime(2017, 6, 16), new DateTime(2017, 7, 15), 0);
        }

        static void CheckMounthDifferenceDefect(DateTime startDate, DateTime endDate, int expectedDifference)
        {
            Assert.AreEqual(expectedDifference, DateHelper.GetMounthDifferenceDefect(startDate, endDate));
        }
    }
}
