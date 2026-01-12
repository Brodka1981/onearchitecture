PRINT ('/* == Apply Attachments from variable ========================================================== */');
IF EXISTS (
		  SELECT    1
			FROM    [NotificationTemplateAttachments] na
	  INNER JOIN    [Notifications] n
			  ON  n.[NotificationID] = na.[NotificationID]
			 AND na.[NotificationID] = @NotificationID
			 AND na.[LanguageId] = {0}
			 AND na.[ChannelID] = {1}
 FULL OUTER JOIN    @Attachments a
			  ON na.[AttachmentPath] = a.[Path]
		   WHERE  a.[Path] IS NULL
		     OR  na.[AttachmentID] IS NULL
)
BEGIN
	DELETE FROM [NotificationTemplateAttachments] WHERE [NotificationID] = @NotificationID AND [LanguageId] = {0} AND [ChannelID] = {1};

	INSERT INTO [NotificationTemplateAttachments]
           ([NotificationID]
           ,[LanguageID]
           ,[ChannelID]
           ,[AttachmentPath]
           ,[CreatedOnUtc]
           ,[CreatedBy])
    SELECT  @NotificationID --<NotificationID, int,>
           ,{0} --<LanguageID, int,>
           ,{1} --<ChannelID, int,>
           ,[Path] --<AttachmentPath, nvarchar(1000),>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
	  FROM  @Attachments;

	SET @HistoryInsert = 1;
END
