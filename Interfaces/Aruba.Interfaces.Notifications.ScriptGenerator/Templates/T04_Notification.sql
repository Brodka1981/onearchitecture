<#@ template language="C#" inherits="Base" #>

PRINT ('/* == #04_Notification# ST: '<#= SQL(ViewModel.CurrentNotification.ServiceType.Code) #>' - NT: '<#= SQL(ViewModel.CurrentNotification.NotificationType.Code) #>' ========================================================== */');
SET @NotificationID = NULL;
SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = <#= SQL(ViewModel.CurrentNotification.ServiceType.Code) #>;
SELECT @NotificationTypeID = [NotificationTypeID] FROM [NotificationTypes] WHERE [NotificationTypeCode] = <#= SQL(ViewModel.CurrentNotification.NotificationType.Code) #>;
SELECT @NotificationID = [NotificationID] FROM [Notifications] WHERE [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID;

IF(@NotificationID IS NULL)
BEGIN
	INSERT INTO [Notifications]
           ([ServiceTypeID]
           ,[NotificationTypeID]
           ,[Description]
           ,[Priority]
           ,[QueueID]
           ,[MaxRetries]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy]
		   ,[CertificationTypeID])
     VALUES
           (@ServiceTypeID		                                        --<ServiceTypeID, int,>
           ,@NotificationTypeID	                                        --<NotificationTypeID, int,>
           ,<#= UnicodeData(SQL(ViewModel.CurrentNotification.Description)) #>		--<Description, nvarchar(255),>
           ,<#= ViewModel.CurrentNotification.Priority #> 				--<Priority, int,>
           ,<#= ViewModel.CurrentNotification.QueueID #> 				--<QueueID, int,>
           ,<#= ViewModel.CurrentNotification.MaxRetries #> 			--<MaxRetries, int,>
           ,@Now 				                                        --<CreatedOnUtc, datetime,>
           ,@UserName 			                                        --<CreatedBy, nvarchar(50),>
           ,NULL 				                                        --<ModifiedOnUtc, datetime,>
           ,NULL				                                        --<ModifiedBy, nvarchar(50),>
		   ,<#= ViewModel.CurrentNotification.CertificationTypeID #>);	--<CertificationTypeID, int,>

	SELECT @NotificationID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE  [Notifications]
	   SET  [ServiceTypeID] = @ServiceTypeID
		   ,[NotificationTypeID] = @NotificationTypeID
		   ,[Description] = <#= UnicodeData(SQL(ViewModel.CurrentNotification.Description)) #>
		   ,[MaxRetries] = <#= ViewModel.CurrentNotification.MaxRetries #>
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
		   ,[CertificationTypeID] = <#= ViewModel.CurrentNotification.CertificationTypeID #>
	 WHERE  [NotificationID] = @NotificationID
	   AND ([Description] != <#= UnicodeData(SQL(ViewModel.CurrentNotification.Description)) #> 
            OR [MaxRetries] != <#= ViewModel.CurrentNotification.MaxRetries #> OR [CertificationTypeID] != <#= ViewModel.CurrentNotification.CertificationTypeID #>);
END
