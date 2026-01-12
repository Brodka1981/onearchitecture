DECLARE @Description nvarchar(250),
        @ServiceTypeID int,
        @ServiceTypeName nvarchar(1000),
        @LanguageId int,
        @ChannelId int,
        @TemplateTitle nvarchar(1000),
        @TemplateContent nvarchar(max),
        @TemplateContentParameters nvarchar(max), -- 'Par1|Par2|...'
        @ModifiedBy nvarchar(64),
        @NotificationId int

SET @Description = 'Office365 Activation'
SET @ServiceTypeName = 'Office365'
SET @LanguageId = 1
SET @ChannelId = 1
SET @TemplateTitle = 'Conferma Attivazione Servizio @OFFICE365OFFER@ Nr° @IDORDINE@'
SET @TemplateContent = 'Gentile Cliente,' + CHAR(13) + CHAR(10) +
               'ti confermiamo l’avvenuta attivazione del servizio @OFFICE365OFFER@.' + CHAR(13) + CHAR(10) +
               CHAR(13) + CHAR(10) +
               'UTILIZZO DEL SERVIZIO' + CHAR(13) + CHAR(10) +
               'Informazioni in merito all’utilizzo del servizio sono disponibili all’interno del Portale Microsoft.' + CHAR(13) + CHAR(10) +
               CHAR(13) + CHAR(10) +
               'Cordiali Saluti' + CHAR(13) + CHAR(10) +
               '________________________' + CHAR(13) + CHAR(10) +
               'Aruba S.p.A.' + CHAR(13) + CHAR(10) +
               'Servizio Clienti - Aruba.it' + CHAR(13) + CHAR(10) +
               'http://www.aruba.it' + CHAR(13) + CHAR(10) +
               'http://assistenza.aruba.it' + CHAR(13) + CHAR(10) +
               'Call center: +39.0575.0505' + CHAR(13) + CHAR(10) +
               'Fax: +39.0575.862000'
SET @TemplateContentParameters = 'IDORDINE|OFFICE365OFFER'
SET @ModifiedBy = 'admin-infrastructure@aruba.it'


SELECT @ServiceTypeID = ServiceTypeID
FROM [ServiceTypes]
WHERE [ServiceTypeName]= @ServiceTypeName 

SELECT @NotificationId = NotificationID
FROM [Notification]
WHERE [Description] = @Description
  AND [ServiceTypeID] = @ServiceTypeID

IF (NOT EXISTS(SELECT NotificationID
               FROM [NotificationTemplate]
               WHERE [NotificationID] = @NotificationId
                 AND [LanguageID] = @LanguageId
                 AND [ChannelID] = @ChannelId))
BEGIN
    RAISERROR('VLD_NOTIFICATION_NON_EXISTING_TEMPLATE|Notification template does not exist.', 16, 1);
    RETURN
END

DECLARE @contentParams TABLE (
    ContentParam nvarchar(50)
);

DECLARE @paramTemp TABLE (
    NotificationID int NULL,
    IsMandatory bit NULL,
    ContentParam nvarchar(50) NULL
);

INSERT INTO @contentParams
SELECT ID 
FROM fnSplitter(@TemplateContentParameters, '|')

INSERT INTO @paramTemp(NotificationID, IsMandatory, ContentParam)
SELECT NotificationID, IsMandatory, ContentParam
FROM [Parameters] p FULL OUTER JOIN @contentParams cp
    ON (p.ParameterName = cp.ContentParam) 
WHERE p.NotificationID = @NotificationId OR p.NotificationID IS NULL

IF (EXISTS(SELECT * FROM @paramTemp WHERE NotificationID IS NULL))
BEGIN
    RAISERROR('VLD_NOTIFICATION_INVALID_TEMPLATE_PARAMETERS|Invalid parameters.', 16, 1);
    RETURN
END

DECLARE @NOW DATETIME = GETUTCDATE()

-- Template update
UPDATE [NotificationTemplate]
SET [TemplateTitle] = @TemplateTitle, 
    [TemplateContent] = @TemplateContent,
    [ModifiedBy] = @ModifiedBy,
    [ModifiedOnUtc] = @NOW
WHERE [NotificationID] = @NotificationId
  AND [LanguageID] = @LanguageId
  AND [ChannelID] = @ChannelId
