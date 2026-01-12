USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[CreateFiberServiceVoucher]
(
    @ServiceId INT,
    @Code NVARCHAR(250),
	@CreatedOnUtc DATETIME,
	@UpdatedOnUtc DATETIME
)
AS
BEGIN

       INSERT INTO FiberServiceVoucher (
        ServiceId,
        Code,
        CreatedOnUtc,
        UpdatedOnUtc,
        Processed,
        NumberOfAttempts
	)
    VALUES (
        @ServiceId,
        @Code,
        @CreatedOnUtc,
        @UpdatedOnUtc,
        0,
		0
	)
END
GO


