USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SwiteQueueUpdateStatus]    Script Date: 29/06/2017 11:12:30 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SwiteQueueUpdateStatus]') AND type in (N'P', N'PC'))
BEGIN
EXEC dbo.sp_executesql @statement = N'CREATE PROCEDURE [dbo].[SwiteQueueUpdateStatus] AS' 
END
GO

ALTER procedure [dbo].[SwiteQueueUpdateStatus]
	@Guid varchar(36),
	@UnprovisionStartOnUtc datetime = null,
	@UnprovisionEndOnUtc datetime = null,
	@Status int = 0,
	@ErrorMessage varchar(max) = null
AS

UPDATE [SwiteUnprovisionQueue]
SET 
	 UnprovisionStartOnUtc = @UnprovisionStartOnUtc
	,UnprovisionEndOnUtc   = @UnprovisionEndOnUtc
	,Status = @Status
	,ErrorMessage = @ErrorMessage
WHERE GUID = @Guid
GO


