PRINT ('/* == #05_NotificationSender# ST: '{0}' - NT: '{1}' - ProviderType: {2} ========================================================== */');
SET @NotificationSenderID = NULL;
SELECT @NotificationSenderID = [NotificationSenderID] FROM [NotificationSenders] WHERE [NotificationID] = @NotificationID AND [ProviderTypeID] = {2};
IF(@NotificationSenderID IS NULL)
BEGIN
	INSERT INTO [NotificationSenders]
           ([NotificationID]
           ,[ProviderTypeID]
           ,[Sender]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           (@NotificationID --<NotificationID, int,>
           ,{2} --<ProviderTypeID, int,>
           ,{3} --<Sender, varchar(255),>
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
		  ,[ProviderTypeID] = {2}
		  ,[Sender] = {3}
		  ,[ModifiedOnUtc] = @Now
		  ,[ModifiedBy] = @UserName
	 WHERE [NotificationSenderID] = @NotificationSenderID AND [Sender] != {3};
END
