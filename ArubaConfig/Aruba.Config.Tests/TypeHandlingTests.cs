using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace Aruba.Config.Validation.Tests
{
    [TestClass]
    public class TypeHandlingTests
    {
        [TestMethod]
        public void ByteAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(byte)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void SByteAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(sbyte)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void ShortAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(short)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void UShortAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(ushort)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void IntAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(int)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void UIntAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(uint)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void LongAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(long)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void ULongAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(ulong)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void FloatAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(float)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void DoubleAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(double)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void DecimalAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(decimal)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void BoolAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(bool)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void DateTimeAsDate()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(DateTime)) == ValueValidationMethod.Date);
        }

        [TestMethod]
        public void CharAsText()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(char)) == ValueValidationMethod.Text);
        }

        [TestMethod]
        public void NullableByteAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(byte?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableSByteAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(sbyte?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableShortAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(short?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableUShortAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(ushort?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableIntAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(int?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableUIntAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(uint?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableLongAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(long?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableULongAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(ulong?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableFloatAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(float?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableDoubleAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(double?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableDecimalAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(decimal?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableBoolAsNumeric()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(bool?)) == ValueValidationMethod.Numeric);
        }

        [TestMethod]
        public void NullableDateTimeAsDate()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(DateTime?)) == ValueValidationMethod.Date);
        }

        [TestMethod]
        public void NullableCharAsText()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(char?)) == ValueValidationMethod.Text);
        }

        [TestMethod]
        public void StringAsText()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(string)) == ValueValidationMethod.Text);
        }

        [TestMethod]
        public void ReferenceTypeAsReference()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(object)) == ValueValidationMethod.Reference);
        }

        [TestMethod]
        public void GenericTypeAsReference()
        {
            Assert.IsTrue(ValueValidator.GetValidationMethod(typeof(List<int>)) == ValueValidationMethod.Reference);
        }
    }
}