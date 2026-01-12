USE [ArubaNotification]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetDeliveryStatus')
    DROP PROCEDURE dbo.[GetDeliveryStatus]
GO
CREATE PROCEDURE [dbo].[GetDeliveryStatus]
	@ID nvarchar(500)
		
AS
BEGIN
	
	SELECT StatusID    
	  FROM DeliverData
	 WHERE ID = @ID
		   	   
END