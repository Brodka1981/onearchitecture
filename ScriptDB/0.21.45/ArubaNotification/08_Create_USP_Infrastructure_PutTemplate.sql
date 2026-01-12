USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_PutTemplate')
	DROP PROCEDURE [dbo].[USP_Infrastructure_PutTemplate]
GO

CREATE PROCEDURE [dbo].[USP_Infrastructure_PutTemplate]	
	@NotificationId int,
	@LanguageId int,
	@ChannelId int,
	@TemplateTitle nvarchar(1000),
	@TemplateContent nvarchar(max),
	@TemplateContentParameters nvarchar(max), -- 'Par1|Par2|...'
	@ModifiedBy nvarchar(64)
AS
BEGIN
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

	IF (EXISTS(SELECT * FROM @paramTemp WHERE IsMandatory = 1 AND ContentParam IS NULL))
	BEGIN 
		RAISERROR('VLD_NOTIFICATION_REQUIRED_TEMPLATE_PARAMETERS_NOT_USED|Invalid parameters.', 16, 1);
		RETURN
	END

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

END
GO

COMMIT TRAN