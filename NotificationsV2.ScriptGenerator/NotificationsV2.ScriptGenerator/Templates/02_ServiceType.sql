PRINT ('/* == #02_ServiceType# '{0}' ========================================================== */');
SET @ServiceTypeID = NULL;
SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = {0};
IF(@ServiceTypeID IS NULL)
BEGIN
	INSERT INTO [ServiceTypes]
           ([ServiceTypeCode]
           ,[Description]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           ({0} --ServiceTypeCode
           ,{1} --Description
           ,@Now --CreatedOnUtc
           ,@UserName --CreatedBy
           ,NULL --ModifiedOnUtc
           ,NULL --ModifiedBy
		   );

	SELECT @ServiceTypeID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE  [ServiceTypes]
	   SET  [ServiceTypeCode] = {0}
		   ,[Description] = {1}
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
	 WHERE  [ServiceTypeID] = @ServiceTypeID
	   AND ([ServiceTypeCode] != {0} OR [Description] != {1});
END
