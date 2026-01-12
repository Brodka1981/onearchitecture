using Aruba;
using Aruba.Business.DTO;
using Aruba.Workflow.Office365.Management;
using Aruba.Workflow.Office365.Schedulers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestWorkflow.Office365
{
    [TestClass]
    public class UnitTest_WFGetMicrosoftRefreshTokenUrl : UnitTest_Workflow_Base
    {
        [TestMethod]
        public void WFGetMicrosoftRefreshTokenUrl()
        {
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(new Office365MicrosoftRefreshTokenUrl
            {
                RedirectUri = "https://intranet.aruba.it/technorail/Office365/Pages/Admin.aspx",
            });

            messageBrokerRequest.UserContext.UserName = "UnitTest_WFGetMicrosoftRefreshTokenUrl";

            // Instantiate workflow 
            var workflow = new WFGetMicrosoftRefreshTokenUrl(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }


        [TestMethod]
        public void WFCreateMicrosoftRefreshToken()
        {
            var authorizationCode = new SecureString("0.ARAALARkqCyJZ0av2biiIx8NaCaZl5dT4DxDtHrP4Ik_r3AQAPY.AgABBAIAAADnfolhJpSnRYB1SVj-Hgd8AgDs_wUA9P-w91DYlPlrbh0387hQpe6niVGYE3K67Vkv3H3KJXlScyGBXs1RGDL9lIwzBk8P-FyAjROnyXaCOGo4ug1mdzJ_5gvFTUoRnoHECeuXsDwH1S74Fyaf8z9uCLyvc8_OjCK0-ymCITKI_IycfIh2EOK_uOHuUkBnzWiZAe_dhkclHQ1KzQ6NDPz3pwjxde9cwLvE20pSgvF9dc2MEJ3ad2sdwoq0jbpzngnprXBQ35tELrmofynDf3GgxKPNtQwjirEFqkxF33n6oyUia_1IYwwxqUyIZ_Ur8nQEcWV37RN7OxfJHGj0wurgr48uOu2_RU19Y8rsiR2nkmU0_bwcwH74zDFPyw9sqtAPiuV0aTZRP_Ry0YmuvGnqVvWbcvZTjXYVrPHCNWgqJENX8rqHopgFY1D2F72sIr1hTc2FItIdz2iRs3qOhZ-2u01dY-8_f1YBBUkVoTfWh0Dhkofk0CsXG_s20MDLLC0DG1nGVzxPNJtJ0ELtiINVmMfOkn88nBkjt96uhg4M0CMbF0KI-z711S4wv0Pp8XwATvDymrzW4JfbegAX5VrAYZAONvY5fM_IU3rLF4Fo3esD1BxDc3HYptpllSuqgOfEqvR6VDXCnRO8Bzcrk4rvj6B_KpcFO6PLVAeVpu5tTzTa");
            //var authorizationCode = new SecureString("g7do3g/U8Bjmw/x5mZOkoefHBNPilaFoXdHSXKZErnK5/I7Ah8RmdC2Qk8noMbP/+4h0JXtcPQqFBNQFE5ndy6gBcFoNaWszlBgqm6L/o72ONKPkgGZ+zzkPlScC6Apfh9Ertn7lEKp07HOtQs6djGGQKXyekx2GEA8BaXGfL1gDXf+fh/c+ZwQrRmhY3JWBnb1cdNbCj5WTjBQmi2egOn5wxj8UPY3fjHZihd7JtJuD2Qssy1Qe5viHVx6ZQj170nwPp9m7PvXWE/rbQFQWd1Cyx9euZ3pfLgiCZiX6D9E3rg7jF5oS+/5o5eBxSZjYORBlkL2vBoXRqStQNFAj2/AG1DoS74REDm3XDuweMn0m/7QwOzLFpC+yGTAsGWnmZo0y3WSsc1h6kF29k9+01DkyE8+PUQ+lw3zfDuMmh9uFSre/n5rBpMJ5YGf2WF2RUeJv5IP5iPHaJ+aRjbUUXdbCVUHZ0qHpM6F1yDh2juKhUZ8TaU7S1U82vVOVZTPChRVDwGsNekcns7Y8K910/I/tZ05xqky8nZ5x5oX15DSTrKIDjI0BqD8F9QsqVu6CDfUvN9gaJOyGSh2oVGubrfvKBBp0EOfSqYynb+RDOIkQ+fE/gak8tnkT50FNQt/gVXoGmAJsnnNe5xKfIaXGZrEa8eCHFnyE6xif6iRpvQspQe+saM+PisI1eRa0n+PI2bvEAstv//hr+l/AAQcVEQTCjFPFcNgBA+alc6oUEDM2B4JNa383j+0I9n9B2vWmIIwE9D1B4FHXsH46anwqa71sAjdw/4KYwM9ag2rHJIewIrWuy39RC2b7wNDQbzSm6KaXfmyljyCepRmJLG9PyEdBdzKFpL3c98h4NKyTawdPuDjNAFUVP9vhL9v3/giVCe+cZslAtlyaVLokRbxWCgXacSwnJu29KZr/J426Z+vBEHNnWVgpJIhebAyS2owiVotuF/sppIdZ/mAVZhzWV98uFxc+CTcS0TPpzzCgyNWiUt4CnJ+qEAbYQiRHlcnbqO2RO69sZ17oQZYl0swlu1njB/jvvqc9ixdWtS67ebxJ2rpCKnwMVQWDk2bu69dU6+g8xtj6ip6Lmw5WxRblX0dtxQjCZu5QLLTpJwJyk/zKNJSwuJ5R9Nth3biVtx5IMXFtEpKTODjJ9uhhzZUgT01csFQCJmvsk52UtlzJqbRIZdcE17BZr8CstUsr0xxjBdrlDYZ1H9ijyoO0JoFxUOHj5OemGHhf7phKPudJxvaWxMMsBoxohlPoyjqnODJEv5RAOUueUzgdJYFzThCr3uMOMm8yqs2MdQNAxtsREvB8ERwY0Mh6PUMSvvKJTcOl2UnsSe8qUjiYF2Tbo0fMoWCwhVLilmOsGvqVRll9MhIZ83Zd8yzUOGtD49p2MyVhArKNEM3lqUgR2qHBd3qsik5YCjDqyWQx9MdbCMs/YjbPEs2GXpT0H9GoXyutCSrPuY2Ej++wb/vMBv9xQKhx640MM/WpGcsTMecSuE1sSMVM2is0ShSByJyeLNZTurmOLHoLgMLEryu/6LqqEgW2Tg==");

            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(new Office365CreateMicrosoftRefreshToken
            {
                AuthorizationCode = authorizationCode,
                RedirectUri = "https://intranet.aruba.it/technorail/Office365/Pages/Admin.aspx",
            });

            //messageBrokerRequest.UserContext.UserName = "UnitTest_WFCreateMicrosoftRefreshToken";

            // Instantiate workflow 
            var workflow = new WFCreateMicrosoftRefreshToken(messageBrokerRequest);
            //workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
        
        [TestMethod]
        public void WFSendAdminAlertOffice365Email()
        {
            // Incapsulate parameter in MessageBrokerRequest
            var messageBrokerRequest = GetMessageBrokerRequest(new SendAdminAlertOffice365Email
            {
                Message = $"Provisioning Office365"
            });

            messageBrokerRequest.UserContext.UserName = "UnitTest_WFCreateMicrosoftRefreshToken";

            // Instantiate workflow 
            var workflow = new WFSendAdminAlertOffice365Email(messageBrokerRequest);
            workflow.OnExecuteWorkflow = base.MockOnExecuteWorkflow;
            workflow.Run();

            var result = workflow.Result;

            // Test result
            Assert.IsTrue(workflow.IsSuccess, "Workflow not success: {0}", workflow.GetErrorDescription());
        }
    }
}