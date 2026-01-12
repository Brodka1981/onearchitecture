USE [ArubaDelivery]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[SetPSAItemErrorDescription]
(
    @Value NVARCHAR(50),
	@ErrorDescription NVARCHAR(200)
)
AS
BEGIN

 UPDATE [PSAItems] SET [ErrorDescription] = @ErrorDescription, LastUpdateDate = GETUTCDATE() WHERE [Value] = @Value

END
