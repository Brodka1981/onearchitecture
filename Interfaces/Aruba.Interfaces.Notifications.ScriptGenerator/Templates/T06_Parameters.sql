<#@ template language="C#" inherits="Base" #>

<# foreach (var parameter in ViewModel.CurrentNotification.Parameters) { #>

PRINT ('/* == #06_Parameter# ST: '<#= SQL(ViewModel.CurrentNotification.ServiceType.Code) #>' - NT: '<#= SQL(ViewModel.CurrentNotification.NotificationType.Code) #>' - Parameter: '<#= SQL(parameter.Name) #>' ========================================================== */');
IF NOT EXISTS (SELECT 1 FROM [Parameters] WHERE [NotificationID] = @NotificationID AND [ParameterName] = <#= SQL(parameter.Name) #>)
BEGIN
	INSERT INTO [Parameters]
           ([NotificationID]
           ,[ParameterName]
           ,[ParameterTypeID]
           ,[IsMandatory]
           ,[ToObfuscate]
           ,[CreatedOnUtc]
           ,[CreatedBy]
           ,[ModifiedOnUtc]
           ,[ModifiedBy]
		   ,[Note])
     VALUES
           (@NotificationID                     --<NotificationID, int,>
           ,<#= SQL(parameter.Name) #>          --<ParameterName, varchar(50),>
           ,<#= parameter.TypeID #>             --<ParameterTypeID, int,>
           ,<#= SQL(parameter.IsMandatory) #>   --<IsMandatory, bit,>
           ,<#= SQL(parameter.ToObfuscate) #>   --<ToObfuscate, bit,>
           ,@Now                                --<CreatedOnUtc, datetime,>
           ,@UserName                           --<CreatedBy, nvarchar(50),>
           ,NULL                                --<ModifiedOnUtc, datetime,>
           ,NULL                                --<ModifiedBy, nvarchar(50),>
		   ,<#= UnicodeData(SQL(parameter.Note)) #>);        --<Note, nvarchar(250),>
END
ELSE
BEGIN
	UPDATE  [Parameters]
	   SET  [NotificationID] = @NotificationID
		   ,[ParameterName] = <#= SQL(parameter.Name) #>
		   ,[ParameterTypeID] = <#= parameter.TypeID #>
		   ,[IsMandatory] = <#= SQL(parameter.IsMandatory) #>
		   ,[ToObfuscate] = <#= SQL(parameter.ToObfuscate) #>
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
		   ,[Note] = <#= SQL(parameter.Note) #>
	 WHERE  [NotificationID] = @NotificationID AND [ParameterName] = <#= SQL(parameter.Name) #>
	   AND ([ParameterTypeID] != <#= parameter.TypeID #>
	    OR  [IsMandatory] != <#= SQL(parameter.IsMandatory) #>
		OR  [ToObfuscate] != <#= SQL(parameter.ToObfuscate) #>
		OR  [Note] != <#= UnicodeData(SQL(parameter.Note)) #>);
END

<# } #>
