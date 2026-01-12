USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[GetPSAFileChecksum]
(
    @Type NVARCHAR(50)
)
AS
BEGIN

 SELECT [Type], [Checksum], LastUpdateOnUtc FROM [PSAFileChecksum] WHERE [Type] = @Type

END
GO


