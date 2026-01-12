SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetServiceParentId')
	DROP PROCEDURE [dbo].[GetServiceParentId]
GO

CREATE PROCEDURE [dbo].[GetServiceParentId]
	@serviceId INT
AS
BEGIN

	SET NOCOUNT ON

	SELECT ParentServiceID FROM [Services] WHERE ServiceID = @serviceId

END
GO

COMMIT TRAN
