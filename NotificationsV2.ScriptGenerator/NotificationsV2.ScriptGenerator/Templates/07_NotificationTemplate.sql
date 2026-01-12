PRINT ('/* == #07_NotificationTemplate# ST: '{0}' - NT: '{1}' - Language: {2} - Channel: {3} ========================================================== */');
SET @HistoryInsert = 0;
SET @CurrentStatusID = NULL;
SELECT @CurrentStatusID = [StatusID] FROM [NotificationTemplates] WHERE [NotificationID] = @NotificationID AND [LanguageID] = {2} AND [ChannelID] = {3};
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
           ,[Note])
     VALUES
           (@NotificationID --<NotificationID, int,>
           ,{2} --<LanguageID, int,>
           ,{3} --<ChannelID, int,>
           ,{4} --<FormatID, int,>
           ,{5} --<TemplateTitle, nvarchar(1000),>
           ,{6} --<TemplateContent, nvarchar(max),>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL --<ModifiedBy, nvarchar(50),>
           ,1 --Active <StatusID, int,>
           ,{7}); --<Note, nvarchar(250),>

	SET @HistoryInsert = 1;
END
ELSE
BEGIN
	IF(@CurrentStatusID = 4 /* Deleted */)
	BEGIN
		UPDATE [NotificationTemplates]
		   SET [NotificationID] = @NotificationID
			  ,[LanguageID] = {2}
			  ,[ChannelID] = {3}
			  ,[FormatID] = {4}
			  ,[TemplateTitle] = {5}
			  ,[TemplateContent] = {6}
			  ,[CreatedOnUtc] = @Now
			  ,[CreatedBy] = @UserName
			  ,[ModifiedOnUtc] = NULL
			  ,[ModifiedBy] = NULL
			  ,[StatusID] = 1 /* Active */
			  ,[Note] = {7}
		 WHERE [NotificationID] = @NotificationID AND [LanguageID] = {2} AND [ChannelID] = {3};

		SET @HistoryInsert = 1;
	END
	ELSE
	BEGIN
		IF EXISTS (
			SELECT  1 
			  FROM  [NotificationTemplates]
			 WHERE  [NotificationID] = @NotificationID
			   AND  [LanguageID] = {2}
			   AND  [ChannelID] = {3}
			   AND ([FormatID] != {4}
				OR  [TemplateTitle] != {5}
				OR  [TemplateContent] != {6}
				OR  [Note] != {7})
		)
		BEGIN
			UPDATE [NotificationTemplates]
			   SET [NotificationID] = @NotificationID
				  ,[LanguageID] = {2}
				  ,[ChannelID] = {3}
				  ,[FormatID] = {4}
				  ,[TemplateTitle] = {5}
				  ,[TemplateContent] = {6}
				  ,[ModifiedOnUtc] = @Now
				  ,[ModifiedBy] = @UserName
				  ,[StatusID] = 1 /* Active */
				  ,[Note] = {7}
			 WHERE [NotificationID] = @NotificationID AND [LanguageID] = {2} AND [ChannelID] = {3};

			SET @HistoryInsert = 1;
		END
	END
END
