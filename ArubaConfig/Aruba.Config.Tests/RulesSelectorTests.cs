using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.Config.Entities;

namespace Aruba.Config.Validation.Tests
{
    [TestClass]
    public class RulesSelectorTests
    {
        static ValidationRulesCollection rulesForB;
        static ValidationRulesCollection rulesForC;
        static ValidationRulesCollection rulesForD;
        static ValidationRulesCollection rulesForF;

        [ClassInitialize]
        public static void SetupFixture(TestContext context)
        {
            var ruleB1 = ValidationRuleHelper.CreateRuleForTestEntity2("B", 1);
            ruleB1.ValidationRegex = "^([0-9a-zA-Z])+$";

            var ruleC1 = ValidationRuleHelper.CreateRuleForTestEntity2("C", 1);
            ruleC1.CompanyID = 1;
            ruleC1.IsMandatory = true;
            ruleC1.MinValue = 0;
            ruleC1.MaxValue = 100;

            var ruleC2 = ValidationRuleHelper.CreateRuleForTestEntity2("C", 2);
            ruleC2.CompanyID = 2;
            ruleC2.IsMandatory = true;
            ruleC2.MinValue = 10;
            ruleC2.MaxValue = 90;

            var ruleC3 = ValidationRuleHelper.CreateRuleForTestEntity2("C", 3);
            ruleC3.IsMandatory = true;
            ruleC3.MinValue = 20;
            ruleC3.MaxValue = 80;

            var ruleD1 = ValidationRuleHelper.CreateRuleForTestEntity2("D", 1);
            ruleD1.CompanyID = 2;
            ruleD1.ProductFamilyID = 1;
            ruleD1.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2010, 1, 1, 0, 0, 0, DateTimeKind.Utc));

            var ruleD2 = ValidationRuleHelper.CreateRuleForTestEntity2("D", 2);
            ruleD2.CompanyID = 2;
            ruleD2.ProductFamilyID = 2;
            ruleD2.MinValue = ValidationRuleHelper.DateTimeToDecimal(new DateTime(2011, 1, 1, 0, 0, 0, DateTimeKind.Utc));

            var ruleK1 = ValidationRuleHelper.CreateRuleForTestEntity2("K", 3);
            ruleK1.IsMandatory = true;
            ruleK1.ValidationRegex = "^(\\$|€|£)$";

            var ruleK2 = ValidationRuleHelper.CreateRuleForTestEntity2("K", 4);
            ruleK2.IsMandatory = true;
            ruleK2.ValidationRegex = "^(Kc)$";

            var ruleF1 = ValidationRuleHelper.CreateRuleForTestEntity2("F", 1);
            ruleF1.CompanyID = 1;
            ruleF1.ProductFamilyID = 1;
            ruleF1.ProductID = 1;
            ruleF1.ReferencePropertyValidationRule = ruleK1;
            ruleF1.IsMandatory = true;
            ruleF1.MaxValue = 123.45m;

            var ruleF2 = ValidationRuleHelper.CreateRuleForTestEntity2("F", 2);
            ruleF2.CompanyID = 1;
            ruleF2.ProductFamilyID = 1;
            ruleF2.ProductID = 2;
            ruleF2.ReferencePropertyValidationRule = ruleK2;
            ruleF2.IsMandatory = true;
            ruleF2.MaxValue = 4000m;

            rulesForB = new ValidationRulesCollection(new List<ValidationRule>() { ruleB1 });
            rulesForC = new ValidationRulesCollection(new List<ValidationRule>() { ruleC1, ruleC2, ruleC3 });
            rulesForD = new ValidationRulesCollection(new List<ValidationRule>() { ruleD1, ruleD2 });
            rulesForF = new ValidationRulesCollection(new List<ValidationRule>() { ruleF1, ruleF2 });
        }
        
        [TestMethod]
        public void TestCase1()
        {
            var entity = new TestEntity2()
            {
                B = "hello"
            };
            Assert.IsTrue(entity.Validate(rulesForB).Success);
        }

        [TestMethod]
        public void TestCase2()
        {
            var entity = new TestEntity2()
            {
                B = "hello!"
            };
            Assert.IsFalse(entity.Validate(rulesForB).Success);
        }

        [TestMethod]
        public void TestCase3()
        {
            var entity = new TestEntity2()
            {
                B = "hello"
            };
            Assert.IsTrue(entity.Validate(rulesForB, 1).Success);
        }

        [TestMethod]
        public void TestCase4()
        {
            var entity = new TestEntity2()
            {
                B = "hello!"
            };
            Assert.IsFalse(entity.Validate(rulesForB, 1).Success);
        }

        [TestMethod]
        public void TestCase5()
        {
            var entity = new TestEntity2()
            {
                B = "hello"
            };
            Assert.IsTrue(entity.Validate(rulesForB, 1, 1).Success);
        }

        [TestMethod]
        public void TestCase6()
        {
            var entity = new TestEntity2()
            {
                B = "hello!"
            };
            Assert.IsFalse(entity.Validate(rulesForB, 1, 1).Success);
        }

        [TestMethod]
        public void TestCase7()
        {
            var entity = new TestEntity2()
            {
                B = "hello"
            };
            Assert.IsTrue(entity.Validate(rulesForB, 1, 1, 1).Success);
        }

        [TestMethod]
        public void TestCase8()
        {
            var entity = new TestEntity2()
            {
                B = "hello!"
            };
            Assert.IsFalse(entity.Validate(rulesForB, 1, 1, 1).Success);
        }

        [TestMethod]
        public void TestCase9()
        {
            var entity = new TestEntity2()
            {
                C = 50
            };
            Assert.IsTrue(entity.Validate(rulesForC).Success);
        }

        [TestMethod]
        public void TestCase10()
        {
            var entity = new TestEntity2()
            {
                C = -3
            };
            Assert.IsFalse(entity.Validate(rulesForC).Success);
        }

        [TestMethod]
        public void TestCase11()
        {
            var entity = new TestEntity2()
            {
                C = 5
            };
            Assert.IsFalse(entity.Validate(rulesForC, 2).Success);
        }

        [TestMethod]
        public void TestCase12()
        {
            var entity = new TestEntity2()
            {
                C = 5
            };
            Assert.IsFalse(entity.Validate(rulesForC, 3).Success);
        }

        [TestMethod]
        public void TestCase13()
        {
            var entity = new TestEntity2()
            {
                D = new DateTime(2010, 1, 2, 0, 0, 0)
            };
            Assert.IsTrue(entity.Validate(rulesForD).Success);
        }

        [TestMethod]
        public void TestCase14()
        {
            var entity = new TestEntity2()
            {
                D = new DateTime(2010, 1, 2, 0, 0, 0)
            };
            Assert.IsTrue(entity.Validate(rulesForD, 2, 1).Success);
        }

        [TestMethod]
        public void TestCase15()
        {
            var entity = new TestEntity2()
            {
                D = new DateTime(2009, 12, 31, 0, 0, 0)
            };
            Assert.IsFalse(entity.Validate(rulesForD, 2, 1).Success);
        }

        [TestMethod]
        public void TestCase16()
        {
            var entity = new TestEntity2()
            {
                D = new DateTime(2009, 12, 31, 0, 0, 0)
            };
            Assert.IsFalse(entity.Validate(rulesForD, 2, 1, 1).Success);
        }

        [TestMethod]
        public void TestCase17()
        {
            var entity = new TestEntity2()
            {
                D = new DateTime(2010, 1, 2, 0, 0, 0)
            };
            Assert.IsFalse(entity.Validate(rulesForD, 2, 2).Success);
        }

        [TestMethod]
        public void TestCase18()
        {
            var entity = new TestEntity2()
            {
                F = 100,
                K = "$"
            };
            Assert.IsTrue(entity.Validate(rulesForF, 1, 1, 1).Success);
        }


        [TestMethod]
        public void TestCase19()
        {
            var entity = new TestEntity2()
            {
                F = 200,
                K = "$"
            };
            Assert.IsFalse(entity.Validate(rulesForF, 1, 1, 1).Success);
        }

        [TestMethod]
        public void TestCase20()
        {
            var entity = new TestEntity2()
            {
                F = 100,
                K = "H"
            };
            Assert.IsTrue(entity.Validate(rulesForF, 1, 1, 1).Success);
        }

        [TestMethod]
        public void TestCase21()
        {
            var entity = new TestEntity2()
            {
                F = 10000,
                K = "Kc"
            };
            Assert.IsFalse(entity.Validate(rulesForF, 1, 1, 2).Success);
        }

        [TestMethod]
        public void TestCase22()
        {
            var entity = new TestEntity2()
            {
                F = 10000,
                K = "Kc"
            };
            Assert.IsTrue(entity.Validate(rulesForF, 1, 1, 3).Success);
        }
    }
}