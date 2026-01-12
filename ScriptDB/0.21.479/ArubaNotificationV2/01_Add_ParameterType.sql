SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaNotificationV2]
GO

IF NOT EXISTS(SELECT TOP 1 1 FROM [ParameterTypes] WHERE [ParameterTypeID] = 4)
BEGIN
	INSERT INTO [ParameterTypes]
			   ([ParameterTypeID]
			   ,[TypeName]
			   ,[CreatedOnUtc]
			   ,[CreatedBy])
		 VALUES
			   (4
			   ,'decimal'
			   ,GETUTCDATE()
			   ,'system')
END

COMMIT
GO
