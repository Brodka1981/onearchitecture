SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetSpidCustomerDataByIdentityId')
	DROP PROCEDURE [dbo].[GetSpidCustomerDataByIdentityId]
GO

CREATE PROCEDURE [dbo].[GetSpidCustomerDataByIdentityId]
	@IdentityId NVARCHAR(100),	
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET NOCOUNT ON

	IF @IdentityId IS NULL OR @IdentityId = '' BEGIN		
		SET @errorDesc = 'IdentityId is required.'
		SET @returnValue = -1
		RETURN
	END



    SELECT   sis.ServiceId
           , sis.IdentityId
	   , s.CustomerID
	   , s.OrderID
	   , s.LoginID
	   , s.Login
		FROM [SpidIdentityServices] AS sis
		JOIN [Services] AS s on s.ServiceID = sis.ServiceId
	   WHERE  sis.IdentityId = @IdentityId

	SET @returnValue = 1

END
GO

COMMIT TRAN
