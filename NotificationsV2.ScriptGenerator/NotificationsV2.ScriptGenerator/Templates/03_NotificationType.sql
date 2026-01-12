PRINT ('/* == #03_NotificationType# '{0}' ========================================================== */');
SET @NotificationTypeID = NULL;
SELECT @NotificationTypeID = [NotificationTypeID] FROM [NotificationTypes] WHERE [NotificationTypeCode] = {0};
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
           ({0} --NotificationTypeCode
           ,{1} --Description
           ,@Now --CreatedOnUtc
           ,@UserName --CreatedBy
           ,NULL --ModifiedOnUtc
           ,NULL --ModifiedBy
		   );

	SELECT @NotificationTypeID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE  [NotificationTypes]
	   SET  [NotificationTypeCode] = {0}
		   ,[Description] = {1}
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
	 WHERE  [NotificationTypeID] = @NotificationTypeID
	   AND ([NotificationTypeCode] != {0} OR [Description] != {1});
END
