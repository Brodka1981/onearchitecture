SET XACT_ABORT ON
BEGIN TRAN
  
USE [ArubaDelivery]
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'CreateServiceOrderProcessingError')
	DROP PROCEDURE [dbo].[CreateServiceOrderProcessingError]
GO

CREATE PROCEDURE [dbo].[CreateServiceOrderProcessingError]
	@ServiceId INT,
	@OrderId INT,
	@ErrorMessage NVARCHAR(MAX),
	@ID INT OUTPUT
AS
BEGIN

	SET NOCOUNT ON

    INSERT INTO [ServiceOrderProcessingErrors] ([ServiceId], [OrderId], [ErrorMessage], [CreatedOnUtc])
         VALUES (@ServiceId, @OrderId, @ErrorMessage, GETUTCDATE())

	SELECT @ID = SCOPE_IDENTITY()

END
GO

COMMIT TRAN
