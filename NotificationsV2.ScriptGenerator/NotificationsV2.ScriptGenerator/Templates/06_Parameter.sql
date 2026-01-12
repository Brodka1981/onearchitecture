PRINT ('/* == #06_Parameter# ST: '{0}' - NT: '{1}' - Parameter: '{2}' ========================================================== */');
IF NOT EXISTS (SELECT 1 FROM [Parameters] WHERE [NotificationID] = @NotificationID AND [ParameterName] = {2})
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
           (@NotificationID --<NotificationID, int,>
           ,{2} --<ParameterName, varchar(50),>
           ,{3} --<ParameterTypeID, int,>
           ,{4} --<IsMandatory, bit,>
           ,{5} --<ToObfuscate, bit,>
           ,@Now --<CreatedOnUtc, datetime,>
           ,@UserName --<CreatedBy, nvarchar(50),>
           ,NULL --<ModifiedOnUtc, datetime,>
           ,NULL --<ModifiedBy, nvarchar(50),>
		   ,{6}); --<Note, nvarchar(250),>
END
ELSE
BEGIN
	UPDATE  [Parameters]
	   SET  [NotificationID] = @NotificationID
		   ,[ParameterName] = {2}
		   ,[ParameterTypeID] = {3}
		   ,[IsMandatory] = {4}
		   ,[ToObfuscate] = {5}
		   ,[ModifiedOnUtc] = @Now
		   ,[ModifiedBy] = @UserName
		   ,[Note] = {6}
	 WHERE  [NotificationID] = @NotificationID AND [ParameterName] = {2}
	   AND ([ParameterTypeID] != {3}
	    OR  [IsMandatory] != {4}
		OR  [ToObfuscate] != {5}
		OR  [Note] != {6});
END
