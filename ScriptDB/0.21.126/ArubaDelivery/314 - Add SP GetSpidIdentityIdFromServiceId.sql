SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSpidIdentityIdFromServiceId')
	DROP PROCEDURE [dbo].[GetSpidIdentityIdFromServiceId]
GO

CREATE PROCEDURE [dbo].[GetSpidIdentityIdFromServiceId]
	@serviceId INT
AS
BEGIN

	SET NOCOUNT ON

	DECLARE @identityId NVARCHAR(100) = NULL
	DECLARE @parentServiceId INT = NULL
	DECLARE @temp TABLE (IdentityId NVARCHAR(100) NOT NULL)

	SELECT @identityId = [IdentityId] 
	  FROM [SpidIdentityServices] 
	 WHERE [ServiceId] = @serviceId

	IF @identityId IS NOT NULL BEGIN 
		INSERT INTO @temp VALUES (@identityId)
	END

	SELECT @parentServiceId = [ParentServiceID] 
	  FROM [Services] 
	 WHERE [ServiceID] = @serviceId

	IF @parentServiceId IS NOT NULL BEGIN
		SELECT @identityId = [IdentityId] 
		  FROM [SpidIdentityServices] 
		 WHERE [ServiceId] = @parentServiceId

		IF @identityId IS NOT NULL BEGIN 
			INSERT INTO @temp VALUES (@identityId)
		END
	END	

	SELECT * FROM @temp

END
GO

COMMIT TRAN