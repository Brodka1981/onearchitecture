<#@ template language="C#" inherits="Base" #>

PRINT ('/* == Apply Attachments from variable ========================================================== */');
IF EXISTS (
		  SELECT    1
			FROM    [NotificationTemplateAttachments] na
	  INNER JOIN    [Notifications] n
			  ON  n.[NotificationID] = na.[NotificationID]
			 AND na.[NotificationID] = @NotificationID
			 AND na.[LanguageId] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #>
			 AND na.[ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>
 FULL OUTER JOIN    @Attachments a
			  ON na.[AttachmentPath] = a.[Path]
		   WHERE  a.[Path] IS NULL
		     OR  na.[AttachmentID] IS NULL
)
BEGIN
	DELETE FROM [NotificationTemplateAttachments] WHERE [NotificationID] = @NotificationID AND [LanguageId] = <#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> AND [ChannelID] = <#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>;

	INSERT INTO [NotificationTemplateAttachments]
           ([NotificationID]
           ,[LanguageID]
           ,[ChannelID]
           ,[AttachmentPath]
           ,[CreatedOnUtc]
           ,[CreatedBy])
    SELECT  @NotificationID													--<NotificationID, int,>
           ,<#= ViewModel.CurrentNotification.CurrentTemplate.LanguageID #> --<LanguageID, int,>
           ,<#= ViewModel.CurrentNotification.CurrentTemplate.ChannelID #>	--<ChannelID, int,>
           ,[Path]															--<AttachmentPath, nvarchar(1000),>
           ,@Now															--<CreatedOnUtc, datetime,>
           ,@UserName														--<CreatedBy, nvarchar(50),>
	  FROM  @Attachments;

	SET @HistoryInsert = 1;
END
