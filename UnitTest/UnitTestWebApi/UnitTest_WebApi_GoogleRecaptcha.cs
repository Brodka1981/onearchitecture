using Aruba.Business.DTO;
using Aruba.Business.DTO.Enums;
using Aruba.Business.ReadModel;
using Aruba.Workflow.WebApi.Controllers.GoogleRecaptcha;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;

namespace UnitTestWebApi
{
    [TestClass]
    public class UnitTest_WebApi_GoogleRecaptcha : UnitTest_WebApi_Base<GoogleRecaptchaController>
    {

        [TestMethod]
        public void TestPostPostCustomRecaptchaV3Cart()
        {

            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCustomRecaptcha");
            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<CustomRecaptchaRequest>();
            apiRequest.Body.token = "03AFcWeA6c_HMetrtbP8Oea_QT3Gk3p1SHxMcUzjWF6DS3Qo8tsNtHyGjALpVffgyPj8L1IoAOVvoHPxfJSEjqKkYOjihYlSMHSB324r6z42Buw8Wa7sd0HcGq7tuBGS3SdqZtulPKkzy3_dvzt7VtGKjpA_WTHOSDxp_olG5kcFuJqeHWWXxSfBXrG3ZA2Yn4usWLdVbqJSZQkAOSlLyBHzx0IlUjvZuWrIDCJkbhcGh7VxXOv2Eum7Qa9xCaQ2Srkr0BDEs2dzgFQ8pLsYr5PPs4OdmBxxcNa-HuJ6RnRgch37-uTZu4eGK7WWasq-J1HSsta6vipKiExAEgmzTLMCcIgtlDBT-tjYTB7J5PiUFTpE1P9FQIzHOQQSQnuVs2FAY34mk5wiM_rCtS7vaQ_Uwx_IKObDvrlsXNDI8DEkR0SBmBqADsiVQ1jqDg8-8YIBjlFV5r1M449yDdg-E834_PN5ArX5S44X0MJu2Wa0KSzMcDnOQy8UO09V3WVGwiIgCsLduyBnK-oW2oYo0lurpV23eQHDYFAn0tmLxf3Y8uOqrSjlYqt0kVQblsghv98PvpXvnvlKXBwmONtmam17Ka1m_ohFk_ymesZX0w-FaGSRAboBiB_S8dO7GHL1nG2dT--l3h496cekPKtgl8J-OkEkG8SHloW8PxyPnxHYwHLZCV-mcICE42ik4qcmqoksgFjhrC7vQPne8cMEYZ3hlZYSC-RAJOFoUXIgiL8oHa59IubkFSQHfsjZqtIFBNp8VFaIUHBKM9HMlSeOYXQ-XCnkfYDVezbcDEnZoT-mA_6255TE1TV8MnORAIHZ6LdXL0TjfTb1dcJaU-2KX7Ub1iqFZ12hvto_143HEPaN7C6fs05pg76oVY11vlayUF2h0sXzATdXY1Xi2SdLrIgcyokbC0GzKTqgRGtCrud4dofw-HD6grehkk6YNiS1a9lwn4DYeH15gA5hOfnEogowgPo4FBSPMb_N8NqEh8cd-l92mMA8Je2iXAPqr48OBsy9Ti9zBNkxPuCJTF3EFbyKEl3HL-cGNzbYa4c_-YMbRvGVhm7SpA3nIe9N1ihiYfSH00V_I-8P4101jXR1sqsHWS_V6P_QmQiuLu6_jZ6FF7gBGAxt6vpjFQRmIr1SfwABVazG_5dQ7f4HwsPuBkljS-gzBhm9dysTJ9a3cm428D5dg7z9tmwBca8fFxzi1HneIfMASnvJtHaS0IcCcGGlJndvflgdFvQlSYWUeHnXd7ZPYDNYF74dVWMaXItDNNwFK_Hb3YBwsUOV6vgprHbnenRBzb0AqHeOTWaw9-q4ok3EkoHgiC32Yj5pkgRH1v-z_TcC98w8qvLhxpgeU6LTc0ynCOd7b9TX599S4Sa3R2NqJ-693gBqYDLY0XzKzkGg_eYDDUMeS06ySRA8w0MNYBChUcvYFkr3taoYX3bdDYUEKvT13J9Y_GkGRUHWtpRM8S7L6iaL5CT2IkbZUpq7dR2z2Bd7Kwk6Hc7lFMQDhdkBhxm_E9LrvPfj1X2xDj0l5G8z7E2BEshkIV5tVMAW4kc23weOy2l4MNA9ZiUw7aQX4IoyzB7FsAOy0nx42ZDejYuY0OfMxImkyCghNMa9pI8Vgo2BmjRcCGfNdijsZfUyMNQQtIqH1dUEHddHfbd8TDb_CQA7923WdNHxRJ7pfDXuIqDoLAGg";
            apiRequest.Body.version = Aruba.Business.DTO.Enums.GoogleRecaptchaVersionEnum.V3;
            apiRequest.Body.nameId = "cart";

            // Call WebAPi
            var apiResponse = Controller.PostCustomRecaptcha(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void TestPostPostCustomRecaptchaV2Cart()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCustomRecaptcha");

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<CustomRecaptchaRequest>();
            apiRequest.Body.token = "03AL8dmw9eFHh3VFiXx2jl9OdLKiJrmsnlo1m-t8p9i1tdVbgw3KPxKdEWMdEHPIiTvEwlwpyRSTtcr3GYMmb3Z8WgHKTg1N-VaWyjsebaeAe8KN0SpGl33wzPzWRFsdoYuG_8vU-q4YrF8Nnd9a6rEdvbEhDZscn-aT0dbjZW84ua3-pFBDjEgl-wvj5MR9sF0GEc7d9t0W_GjsP2nzvzKOh7c-zl-AhRREHtGF3-HDUmXWrLHu2g6eCrWP00hL243kIwFVSs2eD76Ki9tnTVtq78teYXPVqx58xwxuy1gO5-zxzFIyEVJe2e3KMF-Kbj-ZrnjFE56YYhKcQZzIjMK8HtYoTfPMV3-Z-IQLEMzrbItcN5Po6IoU_zObkS9D4qFFDg09H0lYf1Awp59YyHkSFtUxr-4TpzcQZwniBHtRbQs4l1iMMDN8azmOi5PBwSwqpfUKJ7ZaV_qr4lPV0w6UKeVdQ2UeDDpcvKyE0kustGAxElxaHB7JjVGi5-Mgm5zaPGfLJLHmhO9fC22-zIDwY8ciO0z8uC2A";
            apiRequest.Body.version = Aruba.Business.DTO.Enums.GoogleRecaptchaVersionEnum.V2;
            apiRequest.Body.nameId = "cart";

            // Call WebAPi
            var apiResponse = Controller.PostCustomRecaptcha(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void TestPostPostCustomRecaptchaV3Customerarea()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCustomRecaptcha");

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<CustomRecaptchaRequest>();
            apiRequest.Body.token = "03AL8dmw9eFHh3VFiXx2jl9OdLKiJrmsnlo1m-t8p9i1tdVbgw3KPxKdEWMdEHPIiTvEwlwpyRSTtcr3GYMmb3Z8WgHKTg1N-VaWyjsebaeAe8KN0SpGl33wzPzWRFsdoYuG_8vU-q4YrF8Nnd9a6rEdvbEhDZscn-aT0dbjZW84ua3-pFBDjEgl-wvj5MR9sF0GEc7d9t0W_GjsP2nzvzKOh7c-zl-AhRREHtGF3-HDUmXWrLHu2g6eCrWP00hL243kIwFVSs2eD76Ki9tnTVtq78teYXPVqx58xwxuy1gO5-zxzFIyEVJe2e3KMF-Kbj-ZrnjFE56YYhKcQZzIjMK8HtYoTfPMV3-Z-IQLEMzrbItcN5Po6IoU_zObkS9D4qFFDg09H0lYf1Awp59YyHkSFtUxr-4TpzcQZwniBHtRbQs4l1iMMDN8azmOi5PBwSwqpfUKJ7ZaV_qr4lPV0w6UKeVdQ2UeDDpcvKyE0kustGAxElxaHB7JjVGi5-Mgm5zaPGfLJLHmhO9fC22-zIDwY8ciO0z8uC2A";
            apiRequest.Body.version = Aruba.Business.DTO.Enums.GoogleRecaptchaVersionEnum.V3;
            apiRequest.Body.nameId = "cart";

            // Call WebAPi
            var apiResponse = Controller.PostCustomRecaptcha(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void TestPostPostCustomRecaptchaV2Customerarea()
        {
            // Configure controller
            ConfigureController(HttpMethod.Post, "PostCustomRecaptcha");

            // Prepare ApiRequest
            var apiRequest = GetDefaultApiRequest<CustomRecaptchaRequest>();
            apiRequest.Body.token = "03AL8dmw9eFHh3VFiXx2jl9OdLKiJrmsnlo1m-t8p9i1tdVbgw3KPxKdEWMdEHPIiTvEwlwpyRSTtcr3GYMmb3Z8WgHKTg1N-VaWyjsebaeAe8KN0SpGl33wzPzWRFsdoYuG_8vU-q4YrF8Nnd9a6rEdvbEhDZscn-aT0dbjZW84ua3-pFBDjEgl-wvj5MR9sF0GEc7d9t0W_GjsP2nzvzKOh7c-zl-AhRREHtGF3-HDUmXWrLHu2g6eCrWP00hL243kIwFVSs2eD76Ki9tnTVtq78teYXPVqx58xwxuy1gO5-zxzFIyEVJe2e3KMF-Kbj-ZrnjFE56YYhKcQZzIjMK8HtYoTfPMV3-Z-IQLEMzrbItcN5Po6IoU_zObkS9D4qFFDg09H0lYf1Awp59YyHkSFtUxr-4TpzcQZwniBHtRbQs4l1iMMDN8azmOi5PBwSwqpfUKJ7ZaV_qr4lPV0w6UKeVdQ2UeDDpcvKyE0kustGAxElxaHB7JjVGi5-Mgm5zaPGfLJLHmhO9fC22-zIDwY8ciO0z8uC2A";
            apiRequest.Body.version = Aruba.Business.DTO.Enums.GoogleRecaptchaVersionEnum.V2;
            apiRequest.Body.nameId = "cart";

            // Call WebAPi
            var apiResponse = Controller.PostCustomRecaptcha(apiRequest.Body);
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void TestGetRecaptchaSiteKey()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetRecaptchaSiteKey");

           // var respAuth = Authenticate(DefaultUserAuthData);
           // Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetRecaptchaSiteKey(GoogleRecaptchaVersionEnum.V3, "cart");
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
        [TestMethod]
        public void TestGetSettings()
        {
            // Configure controller
            ConfigureController(HttpMethod.Get, "GetSettings");

          //  var respAuth = Authenticate(DefaultUserAuthData);
          //  Assert.IsTrue(respAuth.Success, "Web api authentication error: {0}", respAuth.ResultMessage);

            // Call WebAPi
            var apiResponse = Controller.GetSettings();
            Assert.IsTrue(apiResponse.Success, "Web api error: {0}", apiResponse.ResultMessage);
        }
    }
}