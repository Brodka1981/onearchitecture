SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateSpidIdentityIdentificationType')
	DROP PROCEDURE [dbo].[UpdateSpidIdentityIdentificationType]
GO

CREATE PROCEDURE [dbo].[UpdateSpidIdentityIdentificationType]
	@ServiceID INT,
	@NewIdentificationTypeCode NVARCHAR(50),
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN
	IF NOT EXISTS(SELECT * FROM SpidIdentityServices WHERE ServiceID = @ServiceID) BEGIN
		SET @errorDesc = 'Identity does not exist.'
		SET @returnValue = -1
		RETURN
	END

	DECLARE @NewIdentificationId INT;

	SELECT @NewIdentificationId = Id 
	  FROM SpidIdentificationTypes
	 WHERE Code = @NewIdentificationTypeCode

	 IF @NewIdentificationId IS NULL BEGIN
		SET @errorDesc = 'Identification type does not exist.'
		SET @returnValue = -1
		RETURN
	END

	UPDATE SpidIdentityServices
	   SET IdentificationTypeId = @NewIdentificationId
	 WHERE ServiceId = @ServiceID

	SET @returnValue = 1
END
GO

COMMIT TRAN
