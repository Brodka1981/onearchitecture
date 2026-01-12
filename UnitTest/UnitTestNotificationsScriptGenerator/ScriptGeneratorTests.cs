using System;
using Aruba.Interfaces.Common;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.ScriptGenerator.Entities;
using Aruba.Interfaces.Notifications.ScriptGenerator.Templates;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Collections.Generic;
using Aruba.Business.Notifications.Model.DTO;
using Aruba.Interfaces.Notifications.ScriptGenerator;

namespace UnitTestNotificationsScriptGenerator
{
    [TestClass]
    public class ScriptGeneratorTests
    {
        ReleaseViewModel _viewModel;

        [TestInitialize]
        public void Init()
        {
            _viewModel = new ReleaseViewModel
            {
                Name = "TestRelease",
                ScriptVersion = 1,
                Code = "TEST_REL",
                Description = "Created from UnitTest",
                ExternalUrl = null,    
                ReleaseCreatorUserName = "s.fantini@aruba.it"
            };

            var nVM = new NotificationViewModel
            {
                CertificationTypeID = 1,
                Description = "Benvenuto",
                MaxRetries = 10,
                NotificationType = new NotificationTypeViewModel { Code = "NT_TEST_BENVENUTO", Description = "Benvenuto" },
                ServiceType = new ServiceTypeViewModel { Code = "ST_UNIT_TEST", Description = "Unit testing service type"},
                Parameters = new List<ParameterViewModel> 
                {
                    new ParameterViewModel
                    {
                        IsMandatory = false,
                        Name = "NOME",
                        Note = "",
                        ToObfuscate = false,
                        TypeID = 1
                    }
                },
                QueueID = 1,
                Senders = new List<NotificationSenderViewModel> { }
            };

            nVM.AddTemplate(new NotificationTemplateViewModel
            {
                Attachments = new List<AttachmentViewModel>(),
                ChannelID = 1,
                Content = "Benvenuto utente, spero si troverà bene a usare i nostri sistemi.",
                FormatID = 1,
                LanguageID = 1,
                MasterTemplate = new MasterTemplateViewModel
                {
                    Name = "MT1",
                    Content = "{CONTENT} -- ARUBA S.P.A",
                    Description = "master template test 1",
                    Note = "",
                    Resources = new List<ResourceViewModel>(),
                    Snippets = new List<SnippetViewModel>()
                },
                Note = "creato per test",
                Title = "Benvenuto",
                UsedParameters = new List<ParameterViewModel>(),
                UsedResources = new List<ResourceViewModel>(),
                UsedSnippets = new List<SnippetViewModel>()
            });

            nVM.AddTemplate(new NotificationTemplateViewModel
            {
                Attachments = new List<AttachmentViewModel>(),
                ChannelID = 1,
                Content = "Benvenuto utente, spero si troverà bene a usare i nostri sistemi.",
                FormatID = 1,
                LanguageID = 2,
                MasterTemplate = new MasterTemplateViewModel
                {
                    Name = "MT1",
                    Content = "{CONTENT} -- ARUBA SPA",
                    Description = "master template test 1",
                    Note = "",
                    Resources = new List<ResourceViewModel>(),
                    Snippets = new List<SnippetViewModel>()
                },
                Note = "creato per test",
                Title = "Benvenuto",
                UsedParameters = new List<ParameterViewModel>(),
                UsedResources = new List<ResourceViewModel>(),
                UsedSnippets = new List<SnippetViewModel>()
            });

            nVM.AddTemplate(new NotificationTemplateViewModel
            {
                Attachments = new List<AttachmentViewModel>(),
                ChannelID = 1,
                Content = "Welcome user, we hope you'll be good using our systems.",
                FormatID = 1,
                LanguageID = 3,
                MasterTemplate = null,
                Note = "creato per test",
                Title = "Welcome",
                UsedParameters = new List<ParameterViewModel>(),
                UsedResources = new List<ResourceViewModel>(),
                UsedSnippets = new List<SnippetViewModel>()
            });

            _viewModel.AddNotification(nVM);
        }

        [TestMethod]
        public void Test_Service()
        {
            try
            {
                var sg = new ScriptGenerator(_viewModel);
                var res = sg.CreateScripts();
                Assert.IsNotNull(res);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        [TestMethod]
        public void Test_Initialize_Template()
        {
            var renderedTemplate = RenderTemplate<Initialize>();
            Assert.IsTrue(renderedTemplate.Contains($"Release Name: { _viewModel.Name }"));
            Assert.IsTrue(renderedTemplate.Contains($"Script Version: { _viewModel.ScriptVersion }"));
        }

        [TestMethod]
        public void Test_ServiceType_Template()
        {
            //var renderedTemplate = RenderTemplate<T02_ServiceType>();
            /*Assert.IsTrue(renderedTemplate.Contains($"Release Name: { _viewModel.ReleaseName }"));
            Assert.IsTrue(renderedTemplate.Contains($"Script Version: { _viewModel.ScriptVersion }"));*/
        }

        private string RenderTemplate<T>() where T : Base, new()
        {
            var template = new T();
            template.SetViewModel(_viewModel);
            return template.TransformText();
        }
    }
}
