USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetCustomerDocumentRelatedService')
	DROP PROCEDURE [dbo].[SetCustomerDocumentRelatedService]
GO

CREATE PROCEDURE [dbo].[SetCustomerDocumentRelatedService]
(
	@ServiceCustomerDocumentId INT,
	@ServiceId INT,
	@ServiceTypeId INT
)
AS
BEGIN

	UPDATE ServiceCustomerDocumentRelatedServices
	SET ServiceCustomerDocumentId = @ServiceCustomerDocumentId
	WHERE ServiceTypeId = @ServiceTypeId AND ServiceId = @ServiceId

	IF @@ROWCOUNT = 0
	BEGIN

		INSERT INTO ServiceCustomerDocumentRelatedServices (
			ServiceCustomerDocumentId,
			ServiceTypeId,
			ServiceId,
			Active,
			UpdatedOnUtc
		)
		VALUES (
			@ServiceCustomerDocumentId,
			@ServiceTypeId,
			@ServiceId,
			0,
			GETUTCDATE()
		)

	END

END