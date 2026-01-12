using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Aruba.Config.Validation.Tests
{
    [TestClass]
    public class ValidationTests
    {
        #region Numeric validation

        [TestMethod]
        public void NumericPropertyIsInRange()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MinValue = -5;
            rule.MaxValue = 5;

            var entity = new TestEntity1()
            {
                IntProperty = 2
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsOutOfRange()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MinValue = -5;
            rule.MaxValue = 5;

            var entity = new TestEntity1()
            {
                IntProperty = 15
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsGreaterThanMinValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MinValue = -5;

            var entity = new TestEntity1()
            {
                IntProperty = -4
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsLowerThanMinValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MinValue = -5;

            var entity = new TestEntity1()
            {
                IntProperty = -6
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsEqualToMinValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MinValue = -5;

            var entity = new TestEntity1()
            {
                IntProperty = -5
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsGreaterThanMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MaxValue = 5;

            var entity = new TestEntity1()
            {
                IntProperty = 6
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsLowerThanMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MaxValue = 5;

            var entity = new TestEntity1()
            {
                IntProperty = 4
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsEqualToMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MaxValue = 5;

            var entity = new TestEntity1()
            {
                IntProperty = 5
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyIsEqualToMinValueAndMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            rule.MinValue = 5;
            rule.MaxValue = 5;

            var entity = new TestEntity1()
            {
                IntProperty = 5
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NullableNumericPropertyIsMandatoryAndSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NullableIntProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                NullableIntProperty = 5
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NullableNumericPropertyIsMandatoryAndNotSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NullableIntProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                NullableIntProperty = null
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyMatchesRegex()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DoubleProperty");
            rule.ValidationRegex = "^(4.5|6)$";

            var entity = new TestEntity1()
            {
                DoubleProperty = 4.5
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NumericPropertyDoesNotMatchRegex()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DoubleProperty");
            rule.ValidationRegex = "^(4.5|6)$";

            var entity = new TestEntity1()
            {
                DoubleProperty = 4.6
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        #endregion

        #region Date validation

        [TestMethod]
        public void DatePropertyIsInRange()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc));
            rule.MaxValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 5, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 3, 8, 0, 0, DateTimeKind.Utc)
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsOutOfRange()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc));
            rule.MaxValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 5, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 5, 8, 0, 1, DateTimeKind.Utc)
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsGreaterThanMinValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 1, 8, 0, 1, DateTimeKind.Utc)
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsLowerThanMinValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 1, 7, 59, 59, DateTimeKind.Utc)
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsEqualToMinValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc)
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsGreaterThanMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MaxValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 5, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 5, 8, 0, 1, DateTimeKind.Utc)
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsLowerThanMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MaxValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 5, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 5, 7, 59, 59, DateTimeKind.Utc)
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsEqualToMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MaxValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 5, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 5, 8, 0, 0, DateTimeKind.Utc)
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void DatePropertyIsEqualToMinValueAndMaxValue()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("DateTimeProperty");
            rule.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc));
            rule.MaxValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc));

            var entity = new TestEntity1()
            {
                DateTimeProperty = new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc)
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NullableDatePropertyIsMandatoryAndSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NullableDateTimeProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                NullableDateTimeProperty = new DateTime(2014, 5, 1, 8, 0, 0, DateTimeKind.Utc)
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NullableDatePropertyIsMandatoryAndNotSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NullableDateTimeProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                NullableDateTimeProperty = null
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        #endregion

        #region Text validation

        [TestMethod]
        public void TextPropertyMatchesRegex()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("StringProperty");
            rule.ValidationRegex = "[0-9]+[a-z]+[0-9]+";

            var entity = new TestEntity1()
            {
                StringProperty = "123abc123"
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void TextPropertyDoesNotMatchRegex()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("StringProperty");
            rule.ValidationRegex = "[0-9]+[a-z]+[0-9]+";

            var entity = new TestEntity1()
            {
                StringProperty = "123123"
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void TextPropertyIsMandatoryAndSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("StringProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                StringProperty = "abc123"
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void TextPropertyIsMandatoryAndNotSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("StringProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                StringProperty = null
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        #endregion

        #region Reference type validation

        [TestMethod]
        public void ReferenceTypePropertyIsMandatoryAndSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("ObjectProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                ObjectProperty = new object()
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void ReferenceTypePropertyIsMandatoryAndNotSet()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("ObjectProperty");
            rule.IsMandatory = true;

            var entity = new TestEntity1()
            {
                ObjectProperty = null
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        #endregion

        [TestMethod]
        public void ReferencePropertyValidationRuleApplied()
        {
            var referenceRule = ValidationRuleHelper.CreateRuleForTestEntity1("ShortProperty");
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            referenceRule.MinValue = 20;
            rule.MaxValue = 10;
            rule.ReferencePropertyValidationRule = referenceRule;

            var entity = new TestEntity1()
            {
                ShortProperty = 21,
                IntProperty = 11
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void ReferencePropertyValidationRuleIgnored()
        {
            var referenceRule = ValidationRuleHelper.CreateRuleForTestEntity1("ShortProperty");
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            referenceRule.MinValue = 20;
            rule.MaxValue = 10;
            rule.ReferencePropertyValidationRule = referenceRule;

            var entity = new TestEntity1()
            {
                ShortProperty = 19,
                IntProperty = 11
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void ValidatedPropertyDoesNotExistRuleIgnored()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NotExistingProperty");

            var entity = new TestEntity1();

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void AppropriateValidationRulesNotFound()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NotExistingProperty");

            var entity = new TestEntity1()
            {
                IntProperty = 10
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void CascadedReferencePropertyValidationRuleApplied()
        {
            var referenceRule1 = ValidationRuleHelper.CreateRuleForTestEntity1("ShortProperty");
            var referenceRule2 = ValidationRuleHelper.CreateRuleForTestEntity1("ByteProperty");
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            referenceRule1.MinValue = 20;
            referenceRule2.MinValue = 15;
            rule.MaxValue = 10;
            referenceRule1.ReferencePropertyValidationRule = referenceRule2;
            rule.ReferencePropertyValidationRule = referenceRule1;

            var entity = new TestEntity1()
            {
                ShortProperty = 21,
                ByteProperty = 16,
                IntProperty = 11
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void CascadedReferencePropertyValidationRuleIgnored()
        {
            var referenceRule1 = ValidationRuleHelper.CreateRuleForTestEntity1("ShortProperty");
            var referenceRule2 = ValidationRuleHelper.CreateRuleForTestEntity1("ByteProperty");
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            referenceRule1.MinValue = 20;
            referenceRule2.MinValue = 15;
            rule.MaxValue = 10;
            referenceRule1.ReferencePropertyValidationRule = referenceRule2;
            rule.ReferencePropertyValidationRule = referenceRule1;

            var entity = new TestEntity1()
            {
                ShortProperty = 21,
                ByteProperty = 14,
                IntProperty = 11
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NestedPropertyValidationRuleApplied()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NestedPropertyHolder.NestedProperty");
            rule.MaxValue = 10;

            var entity = new TestEntity1()
            {
                NestedPropertyHolder = new TestEntity1.TestEntity1Nested()
                {
                    NestedProperty = 11
                }
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void ValidatedNestedPropertyDoesNotExistRuleIgnored()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NestedPropertyHolder.NotExistingProperty");

            var entity = new TestEntity1()
            {
                NestedPropertyHolder = new TestEntity1.TestEntity1Nested()
                {
                    NestedProperty = 11
                }
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void NestedPropertyHolderNullValidationRuleIgnored()
        {
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("NestedPropertyHolder.NestedProperty");
            rule.MaxValue = 10;

            var entity = new TestEntity1()
            {
                NestedPropertyHolder = null
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void CascadedNestedReferencePropertyHolderNullValidationRuleApplied()
        {
            var referenceRule1 = ValidationRuleHelper.CreateRuleForTestEntity1("NestedPropertyHolder.NestedProperty");
            var referenceRule2 = ValidationRuleHelper.CreateRuleForTestEntity1("ByteProperty");
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            referenceRule1.MinValue = 20;
            referenceRule2.MinValue = 15;
            rule.MaxValue = 10;
            referenceRule1.ReferencePropertyValidationRule = referenceRule2;
            rule.ReferencePropertyValidationRule = referenceRule1;

            var entity = new TestEntity1()
            {
                NestedPropertyHolder = new TestEntity1.TestEntity1Nested()
                {
                    NestedProperty = 21
                },
                ByteProperty = 16,
                IntProperty = 11
            };

            Assert.IsFalse(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }

        [TestMethod]
        public void CascadedNestedReferencePropertyHolderNullValidationRuleIgnored()
        {
            var referenceRule1 = ValidationRuleHelper.CreateRuleForTestEntity1("NestedPropertyHolder.NestedProperty");
            var referenceRule2 = ValidationRuleHelper.CreateRuleForTestEntity1("ByteProperty");
            var rule = ValidationRuleHelper.CreateRuleForTestEntity1("IntProperty");
            referenceRule1.MinValue = 20;
            referenceRule2.MinValue = 15;
            rule.MaxValue = 10;
            referenceRule1.ReferencePropertyValidationRule = referenceRule2;
            rule.ReferencePropertyValidationRule = referenceRule1;

            var entity = new TestEntity1()
            {
                NestedPropertyHolder = null,
                ByteProperty = 16,
                IntProperty = 11
            };

            Assert.IsTrue(entity.Validate(rule.ToValidationRulesCollection()).Success);
        }
    }
}