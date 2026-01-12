USE [ArubaDelivery]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[SetPSAProcessingStartDate]
(
    @Value NVARCHAR(50),
    @ProcessingStartDate DATETIME
)
AS
BEGIN

 UPDATE [PSAItems] SET [ProcessingStartDate] = @ProcessingStartDate, LastUpdateDate = GETUTCDATE() WHERE [Value] = @Value

END
