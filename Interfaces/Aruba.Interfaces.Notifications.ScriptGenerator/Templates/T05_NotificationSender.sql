<#@ template language="C#" inherits="Base" #>

<# foreach (var sender in ViewModel.CurrentNotification.Senders) { #>

PRINT ('/* == #05_NotificationSender# ST: '<#= SQL(ViewModel.CurrentNotification.ServiceType.Code) #>' - NT: '<#= SQL(ViewModel.CurrentNotification.NotificationType.Code) #>' - ProviderType: <#= sender.ProviderTypeID #> ========================================================== */');
SET @NotificationSenderID = NULL;
SELECT @NotificationSenderID = [NotificationSenderID] FROM [NotificationSenders] WHERE [LanguageID] =  <#= sender.LanguageID #> AND [NotificationID] = @NotificationID AND [ProviderTypeID] = <#= sender.ProviderTypeID #>;
IF(@NotificationSenderID IS NULL)
BEGIN
	INSERT INTO [NotificationSenders]
           ([NotificationID]
           ,[ProviderTypeID]
           ,[Sender]
           ,[LanguageID]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           (@NotificationID --<NotificationID, int,>
           ,<#= sender.ProviderTypeID #> --<ProviderTypeID, int,>
           ,<#= SQL(sender.Sender) #> --<Sender, varchar(255),>
           ,<#= sender.LanguageID #> --<LanguageID, int,>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL); --<ModifiedBy, nvarchar(50),>)

	SELECT @NotificationSenderID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE [NotificationSenders]
	   SET [NotificationID] = @NotificationID
		  ,[ProviderTypeID] = <#= sender.ProviderTypeID #>
		  ,[Sender] = <#= SQL(sender.Sender) #>
          ,[LanguageID] = <#= sender.LanguageID #> --<LanguageID, int,>
		  ,[ModifiedOnUtc] = @Now
		  ,[ModifiedBy] = @UserName
	 WHERE [NotificationSenderID] = @NotificationSenderID AND [Sender] != <#= SQL(sender.Sender) #>;
END

<# } #>