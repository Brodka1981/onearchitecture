USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


ALTER PROCEDURE [dbo].USP_ServiceExpiry_PostWindow
	@ChannelType NVARCHAR(50),
    @ProductCode NVARCHAR(50),
	@WindowID UNIQUEIDENTIFIER,
	@Threshold INT,
    @Duration INT
AS
BEGIN
     
    IF EXISTS(
        SELECT 1
        FROM   ServiceExpiryNotificationWindow
        WHERE  ProductCode = @ProductCode
            AND WindowID <> @WindowID
            AND ChannelType = @ChannelType
            AND ( @Threshold >= Threshold AND @Threshold <= Threshold + Duration
                  OR @Threshold <= Threshold  AND @Threshold + @Duration >= Threshold )
    )
    BEGIN
        RAISERROR('VLD_SERVICEEXPIRY_WINDOWOVERLAPS|Window overlaps with an already inserted one.', 16, 1);
        RETURN;
    END
     
	INSERT INTO [dbo].[ServiceExpiryNotificationWindow]
           (
		   [ChannelType]
		   ,[ProductCode]
           ,[WindowID]
           ,[Threshold]
           ,[Duration])
     VALUES
           (@ChannelType
		   ,@ProductCode
           ,@WindowID
           ,@Threshold
           ,@Duration)


END
GO
