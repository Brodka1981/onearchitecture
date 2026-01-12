<#@ template language="C#" inherits="Base" #>

<# foreach(var resource in ViewModel.Resources) { #>

PRINT ('/* == #08_Resource# '<#= SQL(resource.Name) #>' ========================================================== */');
SET @ResourceID = NULL;
SELECT @ResourceID = [ResourceID] FROM [Resources] WHERE [ResourceName] = <#= SQL(resource.Name) #>;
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
           (<#= SQL(resource.Name) #> --<ResourceName, varchar(50),>
           ,<#= UnicodeData(SQL(resource.Url)) #> --<ResourceUrl, nvarchar(1000),>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL); --<ModifiedBy, nvarchar(50),>
END
ELSE
BEGIN
	UPDATE  [Resources]
	   SET  [ResourceName] = <#= SQL(resource.Name) #>
		   ,[ResourceUrl] = <#= UnicodeData(SQL(resource.Url)) #>
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
	 WHERE  [ResourceID] = @ResourceID
	   AND ([ResourceName] != <#= SQL(resource.Name) #> OR [ResourceUrl] != <#= UnicodeData(SQL(resource.Url)) #>);
END

<# } #>
