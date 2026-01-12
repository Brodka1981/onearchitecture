using System;

namespace Aruba.Config.Validation.Tests
{
    internal class TestEntity1
    {
        public class TestEntity1Nested
        {
            public int NestedProperty { get; set; }
        }

        public byte ByteProperty { get; set; }
        public sbyte SByteProperty { get; set; }
        public short ShortProperty { get; set; }
        public ushort UShortProperty { get; set; }
        public int IntProperty { get; set; }
        public uint UIntProperty { get; set; }
        public long LongProperty { get; set; }
        public ulong ULongProperty { get; set; }
        public float FloatProperty { get; set; }
        public double DoubleProperty { get; set; }
        public decimal DecimalProperty { get; set; }
        public bool BoolProperty { get; set; }
        public char CharProperty { get; set; }
        public DateTime DateTimeProperty { get; set; }

        public byte? NullableByteProperty { get; set; }
        public sbyte? NullableSByteProperty { get; set; }
        public short? NullableShortProperty { get; set; }
        public ushort? NullableUShortProperty { get; set; }
        public int? NullableIntProperty { get; set; }
        public uint? NullableUIntProperty { get; set; }
        public long? NullableLongProperty { get; set; }
        public ulong? NullableULongProperty { get; set; }
        public float? NullableFloatProperty { get; set; }
        public double? NullableDoubleProperty { get; set; }
        public decimal? NullableDecimalProperty { get; set; }
        public bool? NullableBoolProperty { get; set; }
        public char? NullableCharProperty { get; set; }
        public DateTime? NullableDateTimeProperty { get; set; }

        public string StringProperty { get; set; }
        public object ObjectProperty { get; set; }

        public TestEntity1Nested NestedPropertyHolder { get; set; }

        internal byte InternalProperty { get; set; }
        protected byte ProtectedProperty { get; set; }
        private byte PrivateProperty { get; set; }

        public void Method() { }
    }
}