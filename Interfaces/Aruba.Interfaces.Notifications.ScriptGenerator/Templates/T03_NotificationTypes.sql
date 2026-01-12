<#@ template language="C#" inherits="Base" #>

<# foreach (var notificationType in ViewModel.GetUniqueNotificationTypes()) { #>

PRINT ('/* == #03_NotificationType# '<#= SQL(notificationType.Code) #>' ========================================================== */');
SET @NotificationTypeID = NULL;
SELECT @NotificationTypeID = [NotificationTypeID] FROM [NotificationTypes] WHERE [NotificationTypeCode] = <#= SQL(notificationType.Code) #>;
IF(@NotificationTypeID IS NULL)
BEGIN
	INSERT INTO [NotificationTypes]
           ([NotificationTypeCode]
           ,[Description]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           (<#= SQL(notificationType.Code) #> --NotificationTypeCode
           ,<#= UnicodeData(SQL(notificationType.Description)) #> --Description nvarchar
           ,@Now --CreatedOnUtc
           ,@UserName --CreatedBy nvarchar
           ,NULL --ModifiedOnUtc
           ,NULL --ModifiedBy
		   );

	SELECT @NotificationTypeID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE  [NotificationTypes]
	   SET  [NotificationTypeCode] = <#= SQL(notificationType.Code) #>
		   ,[Description] = <#= UnicodeData(SQL(notificationType.Description)) #>
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
	 WHERE  [NotificationTypeID] = @NotificationTypeID
	   AND ([NotificationTypeCode] != <#= SQL(notificationType.Code) #> OR [Description] != <#= UnicodeData(SQL(notificationType.Description)) #>);
END

<# } #>