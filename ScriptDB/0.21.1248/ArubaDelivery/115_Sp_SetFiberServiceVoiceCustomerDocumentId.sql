USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetFiberServiceVoiceCustomerDocumentId')
    DROP PROCEDURE [dbo].SetFiberServiceVoiceCustomerDocumentId
GO

CREATE PROCEDURE [dbo].SetFiberServiceVoiceCustomerDocumentId
	@ServiceId INT,
	@CustomerDocumentId INT
AS
BEGIN

    SET NOCOUNT ON

	UPDATE fsv
		SET CustomerDocumentId = @CustomerDocumentId
		FROM FiberServices fs
		JOIN FiberServiceVoices fsv ON fsv.FiberServiceAdditionalServiceId = fs.VoiceAdditionalServiceId
		WHERE ServiceId = @ServiceId

END
GO
