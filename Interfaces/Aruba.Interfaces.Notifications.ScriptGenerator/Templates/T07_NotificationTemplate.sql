<#@ template language="C#" inherits="Base" #>

PRINT ('/* == #07_NotificationTemplate# ST: '<#= SQL(ViewModel.CurrentNotification.ServiceType.Code) #>' - NT: '<#= SQL(ViewModel.CurrentNotification.NotificationType.Code) #>' - Language: <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> - Channel: <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #> ========================================================== */');
SET @HistoryInsert = 0;
SET @CurrentStatusID = NULL;
SELECT @CurrentStatusID = [StatusID] FROM [NotificationTemplates] WHERE [NotificationID] = @NotificationID AND [LanguageID] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> AND [ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>;

SET @MasterTemplateID = NULL;
IF(<#= SQL(ViewModel.CurrentNotification.CurrentTemplate.MasterTemplateName) #> IS NOT NULL)
BEGIN
	SELECT @MasterTemplateID = [MasterTemplateID] FROM [MasterTemplates] WHERE [MasterTemplateName] = <#= SQL(ViewModel.CurrentNotification.CurrentTemplate.MasterTemplateName) #> AND [StatusID] != 4 /* Deleted */;
END

IF(@CurrentStatusID IS NULL)
BEGIN
	INSERT INTO [NotificationTemplates]
           ([NotificationID]
           ,[LanguageID]
           ,[ChannelID]
           ,[FormatID]
           ,[TemplateTitle]
           ,[TemplateContent]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy]
           ,[StatusID]
           ,[Note]
		   ,[MasterTemplateID])
     VALUES
           (@NotificationID														--<NotificationID, int,>
           ,<#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>		--<LanguageID, int,>
           ,<#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>		--<ChannelID, int,>
           ,<#= ViewModel.CurrentNotification.CurrentTemplate.FormatID #>		--<FormatID, int,>
           ,<#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Title)) #>		--<TemplateTitle, nvarchar(1000),>
           ,<#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Content)) #>	--<TemplateContent, nvarchar(max),>
           ,@Now																--<CreatedOnUtc, datetime,>
           ,@UserName															--<CreatedBy, nvarchar(50),>
           ,NULL																--<ModifiedOnUtc, datetime,>
           ,NULL																--<ModifiedBy, nvarchar(50),>
           ,1																	--Active <StatusID, int,>
           ,<#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Note)) #>		--<Note, nvarchar(250),>
		   ,@MasterTemplateID);													--<MasterTemplateID, int,>

	SET @HistoryInsert = 1;
END
ELSE
BEGIN
	IF(@CurrentStatusID = 4 /* Deleted */)
	BEGIN
		UPDATE [NotificationTemplates]
		   SET [NotificationID] = @NotificationID
			  ,[LanguageID] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>
			  ,[ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>
			  ,[FormatID] = <#= ViewModel.CurrentNotification.CurrentTemplate.FormatID #>
			  ,[TemplateTitle] = <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Title)) #>
			  ,[TemplateContent] = <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Content)) #>
			  ,[CreatedOnUtc] = @Now
			  ,[CreatedBy] = @UserName
			  ,[ModifiedOnUtc] = NULL
			  ,[ModifiedBy] = NULL
			  ,[StatusID] = 1 /* Active */
			  ,[Note] = <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Note)) #>
			  ,[MasterTemplateID] = @MasterTemplateID
		 WHERE [NotificationID] = @NotificationID AND [LanguageID] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> AND [ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>;

		SET @HistoryInsert = 1;
	END
	ELSE
	BEGIN
		IF EXISTS (
			SELECT  1 
			  FROM  [NotificationTemplates]
			 WHERE  [NotificationID] = @NotificationID
			   AND  [LanguageID] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>
			   AND  [ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>
			   AND ([FormatID] != <#= ViewModel.CurrentNotification.CurrentTemplate.FormatID #>
				OR  [TemplateTitle] != <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Title)) #>
				OR  [TemplateContent] != <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Content)) #>
				OR  [Note] != <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Note)) #>
				OR  [MasterTemplateID] != @MasterTemplateID)
		)
		BEGIN
			UPDATE [NotificationTemplates]
			   SET [NotificationID] = @NotificationID
				  ,[LanguageID] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>
				  ,[ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>
				  ,[FormatID] = <#= ViewModel.CurrentNotification.CurrentTemplate.FormatID #>
				  ,[TemplateTitle] = <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Title)) #>
				  ,[TemplateContent] = <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Content)) #>
				  ,[ModifiedOnUtc] = @Now
				  ,[ModifiedBy] = @UserName
				  ,[StatusID] = 1 /* Active */
				  ,[Note] = <#= UnicodeData(SQL(ViewModel.CurrentNotification.CurrentTemplate.Note)) #>
				  ,[MasterTemplateID] = @MasterTemplateID
			 WHERE [NotificationID] = @NotificationID AND [LanguageID] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> AND [ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>;

			SET @HistoryInsert = 1;
		END
	END
END
