SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertHostingService')
	DROP PROCEDURE dbo.[InsertHostingService]
GO

CREATE PROCEDURE [dbo].[InsertHostingService]
	@ServiceID INT,
	@HasPlesk BIT,
    @HasFtp BIT
AS
BEGIN
	INSERT INTO [dbo].[HostingServices]
	VALUES (@ServiceID, @HasPlesk, @HasFtp)
END
GO
COMMIT