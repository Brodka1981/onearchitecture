using Aruba.Workflow.Cloud.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow.Cloud
{
    [TestClass]
    public class UnitTest_FPSWebApiCaller
    {
        [TestMethod]
        public void GetRiskAssessment()
        {
            using (var client = new FPSWebApiCaller())
            {
                try
                {
                    var response = client.GetRiskAssessment("92519719").Result;
                    Assert.IsNotNull(response);
                }
                catch (Exception ex)
                {
                    if (ex.InnerException is FPSResponseException)
                    {
                        var fex = (FPSResponseException)ex.InnerException;
                        Assert.Fail(fex.Message);
                    }
                    Assert.Fail(ex.Message);
                }
            }
        }
    }
}
