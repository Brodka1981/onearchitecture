using Aruba.Business.Notifications.Model.DeliveryProvider;
using Aruba.Business.Notifications.Model.Enums;
using Aruba.Interfaces.DeliveryProvider;
using Aruba.Interfaces.DeliveryProvider.Entities;
using Aruba.Interfaces.DeliveryProvider.Interfaces;
using Aruba.Interfaces.Notifications.Model;
using Aruba.Interfaces.Notifications.Model.Extensions;
using Aruba.Interfaces.Notifications.Model.TemplateParser;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Nodes;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Parsing;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering;
using Aruba.Interfaces.Notifications.Model.TemplateParser.Visitors.Rendering.Output;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DTO = Aruba.Business.Notifications.Model.DTO;
using RM = Aruba.Business.Notifications.Model.ReadModel;
using XML = Aruba.Interfaces.Notifications.Model.XMLParameters;

namespace Aruba.Workflow.Notifications.Notifications.SendNotificationSupport
{
    public abstract class SendNotificationOperations : ISendNotificationOperationsEventListener
    {
        protected NOTIFICATIONV2_ModelInterface Model { get; }

        protected DTO.OPSendNotificationBase Parameter { get; }

        protected IEnumerable<string> LanguagesIsoCodes { get; }

        public ISendNotificationOperationsEventListener EventListener { get; set; }

        public SendNotificationOperations(NOTIFICATIONV2_ModelInterface model,
            DTO.OPSendNotificationBase wfParam,
            ISendNotificationOperationsEventListener eventListener = null)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (wfParam == null)
                throw new ArgumentNullException(nameof(wfParam));

            EventListener = eventListener;
            Model = model;
            Parameter = wfParam;
            LanguagesIsoCodes =
                Model.GetLanguages()
                    .Where(l => l.IsoCode != "default")
                    .Select(l => l.IsoCode)
                    .ToList();
        }

        public virtual IDeliveryProvider CreateDeliveryProvider()
        {
            var providerInfo = Model.GetSendingProviderInfo(Parameter.ServiceTypeID, Parameter.ChannelID.Value, Parameter.CertificationType);
            var providerType = (DeliveryProviderTypes)providerInfo.ProviderTypeID;
            return DeliveryProviderFactory.CreateDeliveryProvider(providerType, providerInfo.ProviderConfig);
        }

        private CompositeNode ParseTemplate(string template, params IParser[] parsers)
        {
            var context =
                ParsingContext.New()
                    .AddParsers(parsers)
                    .WithDefaultLastChanceParsers()
                    .Build();
            var templateReader = new TemplateReader(context, template);
            return templateReader.BuildTemplateTree();
        }

        private string RenderTemplate(CompositeNode node, IList<RM.NotificationParameter> parameters,
            IDictionary<string, string> snippets, EscapeKind escapeKind, bool renderObfustacatedParametersValues)
        {
            var sb = new StringBuilder();
            var renderingContext = new RenderingContext(
                parameters: parameters,
                snippets: snippets,
                output: new StringBuilderRenderingOutput(sb),
                parameterConverter: new DefaultParameterConverter()
            );
            renderingContext.ValueCastingIssuesAsError = false;
            renderingContext.PreferredCultureIsoCode = Parameter.LanguageIsoCode;
            renderingContext.CulturesIsoCodes = LanguagesIsoCodes;
            renderingContext.EscapeKind = escapeKind;
            renderingContext.ParameterFormatter = new DefaultParameterFormatter(renderingContext);

            var renderer = new RenderingVisitor(
                renderingContext,
                renderObfustacatedParametersValues);

            node.Accept(renderingContext, renderer);
            return sb.ToString();
        }

        private TemplateParsingResult ParseMessageTitle()
        {
            var renderedTitle = string.Empty;
            var renderedTitleWithObfuscatedParameters = string.Empty;

            if (!string.IsNullOrWhiteSpace(Parameter.TemplatedTitle))
            {

                var root = ParseTemplate(Parameter.TemplatedTitle,
                    new ParameterParser(), new TextBlockParser());

                renderedTitleWithObfuscatedParameters = RenderTemplate(
                    node: root,
                    parameters: Parameter.Parameters,
                    snippets: null,
                    escapeKind: EscapeKind.None,
                    renderObfustacatedParametersValues: false);

                renderedTitle = RenderTemplate(
                    node: root,
                    parameters: Parameter.Parameters,
                    snippets: null,
                    escapeKind: EscapeKind.None,
                    renderObfustacatedParametersValues: true);
            }

            return new TemplateParsingResult(renderedTitle, renderedTitleWithObfuscatedParameters);
        }

        private string ParseBaseTemplatedContent()
        {
            if (string.IsNullOrWhiteSpace(Parameter.BaseTemplatedContent))
                return Parameter.BaseTemplatedContent;

            var root = ParseTemplate(Parameter.BaseTemplatedContent,
                new TextBlockParser(), new SnippetParser(), new SectionParser());

            var snippetsNames = SnippetsParser.GetSnippetsNamesFromText(Parameter.BaseTemplatedContent);
            var snippets = Model.GetSnippetsByName(snippetsNames)
                .ToDictionary(
                    keySelector: s => s.SnippetName,
                    elementSelector: s => s.Snippet);
            ParseSystemParameter(snippets);

            return RenderTemplate(
                node: root,
                parameters: null,
                snippets: snippets,
                escapeKind: GetParametersEscapeKind(),
                renderObfustacatedParametersValues: true);
        }

        private static void ParseSystemParameter(Dictionary<string, string> snippets)
        {
            var keyList = snippets.Keys.ToList();
            foreach (var key in keyList)
            {
                snippets[key] = SystemParameterParser.Execute(snippets[key]);
            }
        }

        private TemplateParsingResult ParseMessageContent()
        {
            var renderedContent = string.Empty;
            var renderedContentWithObfuscatedParameters = string.Empty;

            if (!string.IsNullOrWhiteSpace(Parameter.TemplatedContent))
            {
                var root = ParseTemplate(Parameter.TemplatedContent, ParsingContext.GetAllKnownParsers());

                var snippetsNames = SnippetsParser.GetSnippetsNamesFromText(Parameter.TemplatedContent);
                var snippets = Model.GetSnippetsByName(snippetsNames)
                    .ToDictionary(
                        keySelector: s => s.SnippetName,
                        elementSelector: s => s.Snippet);

                ParseSystemParameter(snippets);

                renderedContentWithObfuscatedParameters = RenderTemplate(
                    node: root,
                    parameters: Parameter.Parameters,
                    snippets: snippets,
                    escapeKind: GetParametersEscapeKind(),
                    renderObfustacatedParametersValues: false);

                renderedContent = RenderTemplate(
                    node: root,
                    parameters: Parameter.Parameters,
                    snippets: snippets,
                    escapeKind: GetParametersEscapeKind(),
                    renderObfustacatedParametersValues: true);
            }

            return new TemplateParsingResult(renderedContent, renderedContentWithObfuscatedParameters);
        }

        protected abstract TemplateParsingResult ExpandTemplateContent(TemplateParsingResult title, TemplateParsingResult content);

        public virtual IMessage CreateMessage()
        {
            var parsedTitle = ParseMessageTitle();
            Parameter.TemplatedTitle = parsedTitle.RenderedTemplate;
            OnAfterMessageTitleDecoded(parsedTitle.RenderedTemplateWithObfuscatedParamters);

            Parameter.BaseTemplatedContent = ParseBaseTemplatedContent();
            // ATTENTION: DynamicParameters for MasterTemplate, which haves this format: "#P:ParameterName#" are managed
            // by DynamicParameterParser in NotificationSendLiteWorkflow.GetStepsAsync().
            // Same for SystemParameters, format: #S:{PARAMETERNAME}# in class SystemParameterParser.
            var parsedContent = ParseMessageContent();

            var expandedTemplateContent = ExpandTemplateContent(parsedTitle, parsedContent);
            Parameter.TemplatedContent = expandedTemplateContent.RenderedTemplate;
            OnAfterMessageContentDecoded(expandedTemplateContent.RenderedTemplateWithObfuscatedParamters);

            var embedded = DecodeDeliveryDataResources();

            Attachment[] attachmentsPath = null;
            if (!string.IsNullOrWhiteSpace(Parameter.Attachments))
            {
                var attachmentsCollection = XMLHelper.ParseXml<XML.SentAttachmentsCollection>(Parameter.Attachments);
                attachmentsPath = attachmentsCollection.Items.Select(a =>
                {
                    switch (a.SentAttachmentType)
                    {
                        case (int)SentAttachmentTypes.Stored:
                            var path = AttachmentsHelper.GetStoredAbsolutePath(a.FilePath);
                            return new Attachment { FilePath = path, FileName = System.IO.Path.GetFileName(path) };

                        case (int)SentAttachmentTypes.Temp:
                            return new Attachment { FilePath = AttachmentsHelper.GetTempAbsolutePath(a.FilePath), FileName = a.FileName };

                        default:
                            throw new NotSupportedException("Unsupported SentAttachmentType");
                    }
                }).ToArray();
            }

            return new Message
            {
                Title = Parameter.TemplatedTitle,
                Content = Parameter.TemplatedContent,
                Attachments = attachmentsPath,
                Format = (MessageFormats)Parameter.MessageFormatId,
                Recipient = Parameter.Recipient,
                Sender = Parameter.Sender,
                EmbeddedResources = embedded.ToArray(),
                ReplyToList = new List<string>() { Parameter.ReplyTo }
            };
        }

        public virtual void ProcessSendResult(SendResult sendResult)
        { }

        private List<EmbeddedResource> DecodeDeliveryDataResources()
        {
            var usedResources = ResourceParser.GetResourcesFromText(Parameter.TemplatedContent);
            var resources = new List<RM.Resource>();
            if (usedResources.Resources.Any())
            {
                resources = Model.GetResourcesByName(usedResources.Resources);
            }

            Parameter.TemplatedContent = ResourceParser.ReplaceResourcesPlaceHolders(Parameter.TemplatedContent,
                res_id =>
                {
                    var res = resources.FirstOrDefault(r => r.ResourceName == res_id);
                    return res != null ? res.ResourceUrl : string.Empty;
                });

            if (usedResources.EmbeddedResources.Any())
                return resources.Where(r => usedResources.EmbeddedResources.Contains(r.ResourceName))
                     .Select(r => new EmbeddedResource
                     {
                         ResourceName = r.ResourceName,
                         ResourceUrl = r.ResourceUrl
                     }).ToList();

            return new List<EmbeddedResource>();
        }

        protected virtual bool IsErrorThatBlocksRetries(DeliveryProviderError deliveryProviderError)
        {
            return false;
        }

        protected abstract EscapeKind GetParametersEscapeKind();

        #region ISendNotificationOperationsTemplateEventListener
        public void OnBeforeSending(int retries)
        {
            EventListener?.OnBeforeSending(retries);
        }

        public void OnAfterSending()
        {
            EventListener?.OnAfterSending();
        }

        public void OnErrorSending(DeliveryProviderError deliveryProviderError, string errorMessage)
        {
            ((ISendNotificationOperationsEventListener)this).
                OnErrorSending(deliveryProviderError, errorMessage, IsErrorThatBlocksRetries(deliveryProviderError));
        }

        void ISendNotificationOperationsEventListener.OnErrorSending(DeliveryProviderError deliveryProviderError, string errorMessage, bool blockSendRetries)
        {
            EventListener?.OnErrorSending(deliveryProviderError, errorMessage, blockSendRetries);
        }

        public void OnAfterMessageContentDecoded(string newContent)
        {
            EventListener?.OnAfterMessageContentDecoded(newContent);
        }

        public void OnAfterMessageTitleDecoded(string newTitle)
        {
            EventListener?.OnAfterMessageTitleDecoded(newTitle);
        }
        #endregion
    }
}
