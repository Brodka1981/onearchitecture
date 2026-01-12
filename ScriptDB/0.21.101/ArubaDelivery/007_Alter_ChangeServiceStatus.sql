USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[ChangeServiceStatus]    Script Date: 13/11/2017 15:11:33 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ChangeServiceStatus]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[ChangeServiceStatus] AS' 
END
GO


ALTER PROCEDURE [dbo].[ChangeServiceStatus]
	@ServiceID INT,
	@ServiceStatusID INT,
	@ExpiresOnUtc datetime,
	@ServiceDeliveryMessage varchar(max) = null,
	@OnUtc datetime,
	@By varchar(128)
AS
BEGIN


	-- HISTORIZE SERVICE
	DECLARE @HistoryBy VARCHAR(50) = 'ChangeServiceStatus' 
	EXEC USP_InsertServicesHistory @ServiceID, @HistoryBy


	UPDATE Services
	set ExpiresOnUtc = (case @ServiceStatusID when  2 then @ExpiresOnUtc when  15 then @ExpiresOnUtc  else ExpiresOnUtc end),
	ActivatedOnUtc = (case @ServiceStatusID when  2 then @OnUtc when  15 then @OnUtc  else ActivatedOnUtc end),
	DeactivatedOnUtc = (case @ServiceStatusID when  6 then @OnUtc else DeactivatedOnUtc end),	
	ServiceStatusID = @ServiceStatusID,
	ServiceDeliveryMessage = @ServiceDeliveryMessage,
	ServiceDeliveryStatusID = (case @ServiceStatusID when  2 then 1 when 6 then 1 else null end),
	ServiceDeliveryOnUtc = (case @ServiceStatusID when  2 then @OnUtc when 6 then @OnUtc else null end),
	ModifiedOnUtc = GETUTCDATE()
	where ServiceID = @ServiceID
END
GO


