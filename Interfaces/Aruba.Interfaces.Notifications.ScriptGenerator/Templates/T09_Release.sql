<#@ template language="C#" inherits="Base" #>

PRINT ('/* == #09_Release# '<#= SQL(ViewModel.Name) #>' ========================================================== */');
SET @ReleaseID = NULL;
SELECT @ReleaseID = [ReleaseID] FROM [Releases] WHERE [ReleaseName] = @ReleaseName;
IF(@ReleaseID IS NULL)
BEGIN
	INSERT INTO [Releases]
           ([ReleaseName]
           ,[StatusID]
           ,[Description]
           ,[ReleaseCode]
           ,[ExternalUrl]
		   ,[ScriptVersion]
           ,[ReleasedOnUtc]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy])
     VALUES
           (@ReleaseName                        --<ReleaseName, varchar(100),>
           ,CASE @IsDev WHEN 1 THEN 1 /*Developing*/ ELSE 4 /*Released*/ END --<StatusID, int,>
           ,<#= UnicodeData(SQL(ViewModel.Description)) #>   --<Description, nvarchar(255),>
           ,<#= SQL(ViewModel.Code) #>          --<ReleaseCode, varchar(50),>
           ,<#= UnicodeData(SQL(ViewModel.ExternalUrl)) #>   --<ExternalUrl, nvarchar(1000),>
		   ,@ScriptVersion                      --<ScriptVersion, int,>
           ,CASE @IsDev WHEN 1 THEN NULL ELSE @Now END         --<ReleasedOnUtc, datetime,>
           ,@Now                                --<CreatedOnUtc, datetime,>
           ,@ReleaseCreatorUserName             --<CreatedBy, nvarchar(50),>
           ,NULL                                --<ModifiedOnUtc, datetime,>
           ,NULL);                              --<ModifiedBy, nvarchar(50),>)

	SELECT @ReleaseID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE [Releases]
	   SET [ReleaseName] = @ReleaseName
		  ,[StatusID] = 4 --4 - Released
		  ,[Description] = <#= UnicodeData(SQL(ViewModel.Description)) #>
		  ,[ReleaseCode] = <#= SQL(ViewModel.Code) #>
		  ,[ExternalUrl] = <#= UnicodeData(SQL(ViewModel.ExternalUrl)) #>
		  ,[ScriptVersion] = @ScriptVersion
		  ,[ReleasedOnUtc] = @Now
		  ,[ModifiedOnUtc] = @Now
		  ,[ModifiedBy] = @ReleaseCreatorUserName
	 WHERE [ReleaseID] = @ReleaseID
END


PRINT ('/* == #ReleaseNotifications# '<#= SQL(ViewModel.Name) #>' ========================================================== */');
