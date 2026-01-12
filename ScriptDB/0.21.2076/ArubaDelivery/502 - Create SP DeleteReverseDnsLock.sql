USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'DeleteReverseDnsLock')
    DROP PROCEDURE [dbo].[DeleteReverseDnsLock]
GO

CREATE PROCEDURE [dbo].[DeleteReverseDnsLock]
(
    @Zone NVARCHAR(100),
    @Result INT OUTPUT    
)
AS
BEGIN
    
    DELETE FROM ReverseDnsLockZones WHERE @Zone = @Zone;
	SET @Result = @@ROWCOUNT    
END