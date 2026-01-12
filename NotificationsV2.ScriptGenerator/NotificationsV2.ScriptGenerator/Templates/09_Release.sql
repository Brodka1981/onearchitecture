PRINT ('/* == #09_Release# '{0}' ========================================================== */');
SET @ReleaseID = NULL;
SELECT @ReleaseID = [ReleaseID] FROM [Releases] WHERE [ReleaseName] = {0};
IF(@ReleaseID IS NULL)
BEGIN
	INSERT INTO [Releases]
           ([ReleaseName]
           ,[StatusID]
           ,[ReleaseNumber]
           ,[Description]
           ,[TestQueue]
           ,[ExternalUrl]
           ,[ReleasedOnUtc]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           ({0} --<ReleaseName, varchar(100),>
           ,3 --3 - Released <StatusID, int,>
           ,{1} --<ReleaseNumber, varchar(50),>
           ,{2} --<Description, nvarchar(255),>
           ,{3} --<TestQueue, int,>
           ,{4} --<ExternalUrl, nvarchar(1000),>
           ,@Now --<ReleasedOnUtc, datetime,>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL); --<ModifiedBy, nvarchar(50),>)

	SELECT @ReleaseID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE [Releases]
	   SET [ReleaseName] = {0}
		  ,[StatusID] = 3 --3 - Released
		  ,[ReleaseNumber] = {1}
		  ,[Description] = {2}
		  ,[TestQueue] = {3}
		  ,[ExternalUrl] = {4}
		  ,[ReleasedOnUtc] = @Now
		  ,[ModifiedOnUtc] = @Now
		  ,[ModifiedBy] = @UserName
	 WHERE [ReleaseID] = @ReleaseID
END


PRINT ('/* == #ReleaseNotifications# '{0}' ========================================================== */');
