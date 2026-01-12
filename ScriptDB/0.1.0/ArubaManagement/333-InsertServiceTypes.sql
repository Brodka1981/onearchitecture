SET XACT_ABORT ON
BEGIN TRANSACTION

	DECLARE @modifiedBy nvarchar(50)
	SET @modifiedBy = N'system'
	
	IF NOT EXISTS (SELECT * FROM [dbo].[SERV_ServiceTypes] WHERE ServiceTypeName = N'Dedicated Servers')
		BEGIN
			INSERT INTO [dbo].[SERV_ServiceTypes] VALUES (1, N'Dedicated Servers', GETDATE(), @modifiedBy, null, null)
		END
		
	IF NOT EXISTS (SELECT * FROM [dbo].[SERV_ServiceTypes] WHERE ServiceTypeName = N'VPS Servers')
		BEGIN
			INSERT INTO [dbo].[SERV_ServiceTypes] VALUES (2, N'VPS Servers', GETDATE(), @modifiedBy, null, null)
		END
			
	IF NOT EXISTS (SELECT * FROM [dbo].[SERV_ServiceTypes] WHERE ServiceTypeName = N'Housing')
		BEGIN
			INSERT INTO [dbo].[SERV_ServiceTypes] VALUES (3, N'Housing', GETDATE(), @modifiedBy, null, null)
		END

COMMIT
GO