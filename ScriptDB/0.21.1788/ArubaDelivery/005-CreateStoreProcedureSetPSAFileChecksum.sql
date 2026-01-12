USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[SetPSAFileChecksum]
(
    @Type NVARCHAR(50),
	@Checksum NVARCHAR(MAX)
)
AS
BEGIN

 UPDATE [PSAFileChecksum] SET [Checksum] = @Checksum, LastUpdateOnUtc = GETUTCDATE() WHERE [Type] = @Type

END
GO


