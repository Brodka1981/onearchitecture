SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaNotificationV2]
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE type = 'P' AND name = 'USP_Notifications_GetNotificationTemplateDraft')
	DROP PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateDraft]
GO

CREATE PROCEDURE [dbo].[USP_Notifications_GetNotificationTemplateDraft]
	@NotificationTemplateDraftID INT,

	@UserName NVARCHAR(50) = NULL,
	@CheckScope BIT = 0
AS
BEGIN
	
	DECLARE @NotificationID INT

	SELECT @NotificationID = [NotificationID]
	  FROM [NotificationTemplateDrafts] 
	 WHERE [NotificationTemplateDraftID] = @NotificationTemplateDraftID


	IF (@NotificationID IS NULL)
	BEGIN
		RAISERROR('VLD_NOTIFICATION_NON_EXISTING_NOTIFICATION_TEMPLATE_DRAFT|Notification Template Draft does not exist.', 16, 1);
		RETURN;
	END


	IF(@CheckScope = 1)
	BEGIN
		DECLARE @ServiceTypeID INT
		SELECT @ServiceTypeID = [ServiceTypeID] FROM [Notifications] WHERE [NotificationID] = @NotificationID
		DECLARE @RC INT
		EXEC @RC = [dbo].[USP_Notifications_CheckUserScope] @UserName, @ServiceTypeID;
		IF(@RC=0) RETURN;
	END


	SELECT d.[NotificationTemplateDraftID]
		  ,d.[NotificationID]
		  ,d.[LanguageID]
		  ,d.[ChannelID]
		  ,d.[FormatID]
		  ,d.[TemplateTitle]
		  ,d.[TemplateContent]
		  ,d.[CreatedOnUtc]
		  ,d.[CreatedBy]
		  ,d.[ModifiedOnUtc]
		  ,d.[ModifiedBy]
		  ,d.[StatusID]
		  ,d.[Note]
		  ,d.[MasterTemplateID]
		  ,d.[Attachments]
		  ,d.[PostponedToUtc]
		  ,  CAST(
				ISNULL(
					(SELECT TOP 1 1 FROM  fnSplitter(d.[UsedResources], '|') ur
							   LEFT JOIN [Resources] r
									  ON r.[ResourceName] = ur.[ID]
								   WHERE r.[ResourceID] IS NULL)
				, 0) 
			 As BIT) As [WrongResources]
		  ,  CAST(
				ISNULL(
					(SELECT TOP 1 1 FROM   (
										  	SELECT T.* FROM (
										  		SELECT CAST(d.[UsedParameters] AS xml) [UsedParameters]
										  	) CASTED
										  	CROSS APPLY 
										  	(
										  		SELECT 
										  			UPPER(x.v.value('(ParameterName/text())[1]', 'varchar(50)')) [ParameterName],
										  			x.v.value('(ParameterTypeID/text())[1]', 'int') [ParameterTypeID]
										  		FROM CASTED.UsedParameters.nodes('//UsedParametersCollection/Items/UsedParameter') x(v)
										  	) T
										   ) up
							   LEFT JOIN   [Parameters] p 
									  ON p.[NotificationID] = d.[NotificationID] 
									 AND p.[ParameterName] = up.[ParameterName]
									 AND   (     up.[ParameterTypeID] = 0 
											  AND p.[ParameterTypeID] IN (1 /* String */, 2 /* Int */, 3 /* DateTime */, 4 /* Decimal */)
											  OR up.[ParameterTypeID] = p.[ParameterTypeID]
										   )
								   WHERE p.[NotificationID] IS NULL)
				, 0) 
			 As BIT) As [WrongParameters]
		  ,  CAST(
				ISNULL(
					(SELECT TOP 1 1 FROM   (
										  	SELECT T.* FROM (
										  		SELECT CAST(d.[UsedSnippets] AS xml) [UsedSnippets]
										  	) CASTED
										  	CROSS APPLY 
										  	(
										  		SELECT 
										  			x.v.value('(SnippetName/text())[1]', 'varchar(50)') [SnippetName],
										  			x.v.value('(Parameters/text())[1]', 'int') [Parameters]
										  		FROM CASTED.[UsedSnippets].nodes('//UsedSnippetsCollection/Items/UsedSnippet') x(v)
										  	) T
										   ) us
				    		   LEFT JOIN   [Snippets] s 
				    				  ON s.[SnippetName] = us.[SnippetName]
									 AND s.[Deleted] = 0
				    			   WHERE s.[SnippetID] IS NULL
									  OR s.[Parameters] != us.[Parameters]
						)
				, 0)
			 As BIT) As [WrongSnippets]
	  FROM   [NotificationTemplateDrafts] d
	 WHERE d.[NotificationTemplateDraftID] = @NotificationTemplateDraftID

END
GO

COMMIT TRAN
GO
