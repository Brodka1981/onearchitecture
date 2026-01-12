USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'AddFiberXboxGamePassVoucherProcessingJob')
    DROP PROCEDURE [dbo].[AddFiberXboxGamePassVoucherProcessingJob]
GO

CREATE PROCEDURE [dbo].[AddFiberXboxGamePassVoucherProcessingJob]
(
    @VoucherId INT, 
    @CreatedOnUtc DATETIME,
    @Result INT OUTPUT
)
AS
BEGIN

    INSERT INTO FiberXboxGamePassVoucherProcessingJobs (
        VoucherId,
        CreatedOnUtc
    )
    VALUES (
        @VoucherId,
        @CreatedOnUtc
    )

    SET @Result = SCOPE_IDENTITY()

END