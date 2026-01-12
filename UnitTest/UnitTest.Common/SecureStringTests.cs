using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aruba;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTest.Common
{
    [TestClass]
    public class SecureStringTests
    {
        [TestMethod]
        public void SecureString_Get_Set_OK()
        {
            SecureString ss = new SecureString();
            
            Assert.AreEqual(null, ss.SecureData);
            Assert.AreEqual(null, ss.GetClearTextValue());

            ss.SetClearTextValue(null);
            Assert.AreEqual(null, ss.SecureData);
            Assert.AreEqual(null, ss.GetClearTextValue());

            ss.SetClearTextValue("");
            Assert.AreEqual("", ss.SecureData);
            Assert.AreEqual("", ss.GetClearTextValue());

            ss.SetClearTextValue("hey there");
            Assert.AreNotEqual("hey there", ss.SecureData);
            Assert.AreEqual("hey there", ss.GetClearTextValue());
        }

        [TestMethod]
        public void SecureString_TestDevDecryption()
        {
            var cryptedValue = "qUOJ3AKHyVe8zDfY8X1V6A==";
            var decryptedValue = "123123";

            var secureString = new SecureString(cryptedValue, true);
            var plainText = secureString.GetClearTextValue();

            Assert.AreEqual(decryptedValue, plainText);
        }

        [TestMethod]
        public void SecureString_TestDevEncryption()
        {
            var decryptedValue = "123123";
            var cryptedValue = "qUOJ3AKHyVe8zDfY8X1V6A==";

            var secureString = new SecureString(decryptedValue, false);

            Assert.AreEqual(cryptedValue, secureString.SecureData);
        }
    }
}
