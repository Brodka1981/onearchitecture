SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetClassIdOfService')
	DROP PROCEDURE [dbo].[GetClassIdOfService]
GO

CREATE PROCEDURE [dbo].[GetClassIdOfService]
	@serviceId INT
AS
BEGIN

	SET NOCOUNT ON

	SELECT ClassOfServiceID FROM [Services] WHERE ServiceID = @serviceId

END
GO

COMMIT TRAN
