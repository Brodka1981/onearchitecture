SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServiceStatus')
	DROP PROCEDURE [dbo].[GetServiceStatus]
GO

CREATE PROCEDURE [dbo].[GetServiceStatus]
	@serviceId INT
AS
BEGIN

	SET NOCOUNT ON

	SELECT ServiceStatusID FROM [Services] WHERE ServiceID = @serviceId

END
GO

COMMIT TRAN
