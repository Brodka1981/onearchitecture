using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Aruba.WebApi.Infrastructure.Controllers.Common.Validators;
using Aruba;
using Aruba.MessageBrokerSystem.Entities;
using System.Linq.Expressions;

namespace UnitTestWebApi
{
    /// <summary>
    /// Descrizione del riepilogo per UnitTest_WebApi_Infrastructure_Helpers
    /// </summary>
    [TestClass]
    public class UnitTest_WebApi_Infrastructure_Validators
    {
        class TestDTO
        {
            public int Key { get; set; }
            public String Value { get; set; }
            public List<String> Values { get; set; }
        }

        private static readonly MessageCode InvalidSortModeMessageCode = new MessageCode("SORTMODE", "Sort Mode Error", MessageCode.enMessageType.Error);
        private static readonly MessageCode InvalidSortFieldMessageCode = new MessageCode("SORTFIELD", "Sort Field Error. Valid Fields are {0}", MessageCode.enMessageType.Error);

        [TestMethod]
        public void ValidateSortingParameters_OK()
        {
            SortingParametersValidator.Validate<TestDTO>("Key", "ASC", InvalidSortFieldMessageCode, InvalidSortModeMessageCode);
            SortingParametersValidator.Validate<TestDTO>("Value", "ASC", InvalidSortFieldMessageCode, InvalidSortModeMessageCode);

            SortingParametersValidator.Validate<TestDTO>("Value", "ASC", InvalidSortFieldMessageCode, InvalidSortModeMessageCode,
                excludedFields: new Expression<Func<TestDTO, object>>[]
                {
                    t => t.Key
                });
        }

        [TestMethod]
        [ExpectedException(typeof(WorkflowOperationException), AllowDerivedTypes = true)]
        public void ValidateSortingParameters_KO()
        {
            SortingParametersValidator.Validate<TestDTO>("Values", "ASC", InvalidSortFieldMessageCode, InvalidSortModeMessageCode);
            SortingParametersValidator.Validate<TestDTO>("Value", "ASC", InvalidSortFieldMessageCode, InvalidSortModeMessageCode,
                excludedFields: new Expression<Func<TestDTO, object>>[]
                {
                    t => t.Value
                });
        }
    }
}
