USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'SetReverseDnsLock')
    DROP PROCEDURE [dbo].[SetReverseDnsLock]
GO

CREATE PROCEDURE [dbo].[SetReverseDnsLock]
(
    @Zone NVARCHAR(100),
    @IP NVARCHAR(50),
    @LockInMin int,
    @Result INT OUTPUT
)
AS
BEGIN
    SET @Result = 0;
    DECLARE @ProcessStartedOnUtc DATETIME = NULL;
    
    SELECT @ProcessStartedOnUtc = ProcessStartedOnUtc FROM ReverseDnsLockZones WHERE @Zone = @Zone;
	
    IF (@ProcessStartedOnUtc IS NULL)
    BEGIN
        INSERT INTO ReverseDnsLockZones ([Zone],[IP],[ProcessStartedOnUtc]) VALUES (@Zone,@IP, DATEADD(minute, @LockInMin, GETUTCDATE()))
        SET @Result = @@ROWCOUNT    
    END
    ELSE
    BEGIN 
		IF (DATEADD(minute, @LockInMin, @ProcessStartedOnUtc) < GETUTCDATE())
			BEGIN
				UPDATE ReverseDnsLockZones SET [IP] = @IP, [ProcessStartedOnUtc] = GETUTCDATE() WHERE [Zone] =  @Zone AND [ProcessStartedOnUtc] = @ProcessStartedOnUtc
				SET @Result = @@ROWCOUNT
			END        
    END   
END