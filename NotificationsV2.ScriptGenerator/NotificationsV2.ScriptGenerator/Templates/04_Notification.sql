PRINT ('/* == #04_Notification# ST: '{0}' - NT: '{1}' ========================================================== */');
SET @NotificationID = NULL;
SELECT @NotificationID = [NotificationID] FROM [Notifications] WHERE [ServiceTypeID] = @ServiceTypeID AND [NotificationTypeID] = @NotificationTypeID;
IF(@NotificationID IS NULL)
BEGIN
	INSERT INTO [Notifications]
           ([ServiceTypeID]
           ,[NotificationTypeID]
           ,[Description]
           ,[Priority]
           ,[MaxRetries]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy]
		   ,[CertificationTypeID])
     VALUES
           (@ServiceTypeID		--<ServiceTypeID, int,>
           ,@NotificationTypeID	--<NotificationTypeID, int,>
           ,{2}				--<Description, nvarchar(255),>
           ,{3} 				--<Priority, int,>
           ,{4} 				--<MaxRetries, int,>
           ,@Now 				--<CreatedOnUtc, datetime,>
           ,@UserName 			--<CreatedBy, nvarchar(50),>
           ,NULL 				--<ModifiedOnUtc, datetime,>
           ,NULL				--<ModifiedBy, nvarchar(50),>
		   ,{5});				--<CertificationTypeID, int,>

	SELECT @NotificationID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE  [Notifications]
	   SET  [ServiceTypeID] = @ServiceTypeID
		   ,[NotificationTypeID] = @NotificationTypeID
		   ,[Description] = {2}
		   ,[Priority] = {3}
		   ,[MaxRetries] = {4}
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
		   ,[CertificationTypeID] = {5}
	 WHERE  [NotificationID] = @NotificationID
	   AND ([Description] != {2} OR [Priority] != {3} OR [MaxRetries] != {4} OR [CertificationTypeID] != {5});
END
