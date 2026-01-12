using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Business.Notifications.Model.ReadModel;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Notifications.DAL.Contexts;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace UnitTestNotificationTemplateEngine
{
    [TestClass]
    public class EngineTests : TemplateEngineTestsBase
    {
        [TestMethod]
        public void TestExistingTemplate()
        {
            try
            {
                //VALORIZZARE SECONDO NECESSITA`
                const int notificationId = 127;
                var parametersValues = new Dictionary<string, string>
                {
                    ["IDORDINE"] = "1",
                    ["LOGIN"] = "simo",
                    ["SCONTO"] = "100,1",
                    ["TOTALE"] = "100",
                    ["TOTALEIVAINCLUSA"] = "122",
                    ["DETTAGLI"] = "[]"
                };                
                //

                var context = new ArubaNotificationsEntities("ArubaNotificationV2");
                var model = new NOTIFICATIONV2_ModelInterface(null);

                var languages = model.GetLanguages()
                    .Where(l => l.IsoCode != "default")
                    .Select(l => l.IsoCode)
                    .ToList();

                var template = model.GetNotificationTemplate(notificationId, 1, (int)DeliveryChannels.Email);

                var parameters = new List<NotificationParameter>();

                foreach (var notificationParam in model.GetParameters(notificationId))
                {
                    parameters.Add(
                        new NotificationParameter
                        {
                            ParameterName = notificationParam.ParameterName,
                            ParameterTypeID = notificationParam.ParameterTypeID,
                            ToObfuscate = notificationParam.ToObfuscate,
                            ParameterValue = parametersValues.ContainsKey(notificationParam.ParameterName) ? parametersValues[notificationParam.ParameterName] : null
                        });
                }

                var snippetsNames = SnippetsParser.GetSnippetsNamesFromText(template.TemplateContent);
                var snippets = snippetsNames.Distinct().ToDictionary(
                    keySelector: name => name,
                    elementSelector: name => model.GetSnippetsByName(new string[] { name }).First().Snippet);

                var result =
                    RenderNotificationTemplate(template.TemplateContent,
                        parameters,
                        snippets,
                        preferredCultureIsoCode: "IT",
                        cultureIsoCodes: languages);

                Console.WriteLine(result);
            }
            catch (Exception e)
            {
                Assert.Fail(e.Message);
            }
        }
    }
}
