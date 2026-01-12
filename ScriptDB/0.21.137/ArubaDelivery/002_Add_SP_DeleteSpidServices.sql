SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'DeleteSpidService') AND type IN (N'P'))
BEGIN
	DROP PROCEDURE [dbo].DeleteSpidService
END
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].DeleteSpidService
(
	@ServiceID INT,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
)
AS
BEGIN

IF @ServiceID IS NULL BEGIN		
	SET @errorDesc = 'ServiceID is null. You must specify one to remove the service.'
	SET @returnValue = -1
	RETURN
END

UPDATE [ArubaDelivery].[dbo].[Services]
	SET [ServiceStatusID] = 10,			
	[DeletedOnUtc] = GETDATE()
	WHERE [ServiceID] = @ServiceID

SET @returnValue = 1

END
GO

COMMIT TRAN