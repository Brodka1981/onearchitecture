PRINT ('/* == #08_Resource# '{0}' ========================================================== */');
SET @ResourceID = NULL;
SELECT @ResourceID = [ResourceID] FROM [Resources] WHERE [ResourceName] = {0};
IF(@ResourceID IS NULL)
BEGIN
	INSERT INTO [Resources]
           ([ResourceName]
           ,[ResourceUrl]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           ({0} --<ResourceName, varchar(50),>
           ,{1} --<ResourceUrl, nvarchar(1000),>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL); --<ModifiedBy, nvarchar(50),>
END
ELSE
BEGIN
	UPDATE  [Resources]
	   SET  [ResourceName] = {0}
		   ,[ResourceUrl] = {1}
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
	 WHERE  [ResourceID] = @ResourceID
	   AND ([ResourceName] != {0} OR [ResourceUrl] != {1});
END
