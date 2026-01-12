USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SetOffice365ServiceDeleted')
DROP PROCEDURE SetOffice365ServiceDeleted
GO

CREATE PROCEDURE [dbo].[SetOffice365ServiceDeleted]
AS
BEGIN

   DECLARE @HistoryBy VARCHAR(50) = 'SetOffice365ServiceDeleted' 
   DECLARE @ServiceID int
   DECLARE @OrderID int


   DECLARE MY_CURSOR CURSOR 
	  LOCAL STATIC READ_ONLY FORWARD_ONLY
   FOR 
   SELECT DISTINCT ServiceId, OrderID
   FROM Services
   WHERE ProvisioningTypeID = 3 
   AND DATEDIFF(DAY,SuspendedOnUtc,GETUTCDATE()) >= 75
   AND ServiceStatusID = 4


   BEGIN TRAN
   OPEN MY_CURSOR

   FETCH NEXT FROM MY_CURSOR INTO @ServiceID, @OrderID

   WHILE @@FETCH_STATUS = 0
   BEGIN 
	  EXEC USP_InsertServicesHistory @ServiceID, @HistoryBy

	  EXEC MarkServiceOrderAsProcessed @ServiceID, @OrderID

	  UPDATE Services 
	  SET ServiceStatusID = 10, DeletedOnUtc = GETUTCDATE()
	  WHERE ServiceID = @ServiceID
	  
	  FETCH NEXT FROM MY_CURSOR INTO @ServiceID, @OrderID

   END

   CLOSE MY_CURSOR
   DEALLOCATE MY_CURSOR
   COMMIT TRAN

END

GO