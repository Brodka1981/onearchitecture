USE [ArubaDelivery]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[SetPSAProcessingEndDate]
(
    @Value NVARCHAR(50),
    @ProcessingEndDate DATETIME
)
AS
BEGIN

 UPDATE [PSAItems] SET [ProcessingEndDate] = @ProcessingEndDate, LastUpdateDate = GETUTCDATE() WHERE [Value] = @Value

END
