USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER   PROCEDURE [dbo].[SetPSAItemStatus]
(
    @Value NVARCHAR(50),
	@PSAProcessingStatusId INT
)
AS
BEGIN

 UPDATE [PSAItems] SET [PSAProcessingStatusId] = @PSAProcessingStatusId, LastUpdateDate = GETDATE() WHERE [Value] = @Value

END
