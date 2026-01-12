<#@ template language="C#" inherits="Base" #>

<# foreach (var serviceType in ViewModel.GetUniqueServiceTypes()) { #>

PRINT ('/* == #02_ServiceType# '<#= SQL(serviceType.Code) #>' ========================================================== */');
SET @ServiceTypeID = NULL;
SELECT @ServiceTypeID = [ServiceTypeID] FROM [ServiceTypes] WHERE [ServiceTypeCode] = <#= SQL(serviceType.Code) #>;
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
           (<#= SQL(serviceType.Code) #> --ServiceTypeCode
           ,<#= UnicodeData(SQL(serviceType.Description)) #> --Description nvarchar
           ,@Now --CreatedOnUtc
           ,@UserName --CreatedBy nvarchar
           ,NULL --ModifiedOnUtc
           ,NULL --ModifiedBy
		   );

	SELECT @ServiceTypeID = SCOPE_IDENTITY();
END
ELSE
BEGIN
	UPDATE  [ServiceTypes]
	   SET  [ServiceTypeCode] = <#= SQL(serviceType.Code) #>
		   ,[Description] = <#= UnicodeData(SQL(serviceType.Description)) #>
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
	 WHERE  [ServiceTypeID] = @ServiceTypeID
	   AND ([ServiceTypeCode] != <#= SQL(serviceType.Code) #> OR [Description] != <#= UnicodeData(SQL(serviceType.Description)) #>);
END

<# } #>