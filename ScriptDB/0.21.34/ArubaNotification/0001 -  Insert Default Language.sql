USE [ArubaNotification]
GO
SET XACT_ABORT ON
BEGIN TRANSACTION
	
	DECLARE @defaultIsoCode nvarchar(50)
	SET @defaultIsoCode = N'default'


	----------------------------------------------------
	------------ Insert default language ---------------
	----------------------------------------------------

	IF NOT EXISTS (SELECT * FROM [dbo].[Languages] WHERE IsoCode=@defaultIsoCode)
	BEGIN
		INSERT INTO [dbo].[Languages] VALUES (10, @defaultIsoCode, N'Default')
	END
	

GO	
COMMIT
GO
