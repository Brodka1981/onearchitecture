USE [ArubaDelivery]
GO
/****** Object:  StoredProcedure [dbo].[SetOffice365ServiceDeleted]    Script Date: 09/02/2017 16:29:10 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE SetOffice365ServiceDeleted
AS
BEGIN

   DECLARE @HistoryBy VARCHAR(50) = 'SetOffice365ServiceDeleted' 
   DECLARE @ServiceID int


   DECLARE MY_CURSOR CURSOR 
	  LOCAL STATIC READ_ONLY FORWARD_ONLY
   FOR 
   SELECT DISTINCT ServiceId 
   FROM Services
   WHERE ProvisioningTypeID = 3 
   AND DATEDIFF(DAY,SuspendedOnUtc,GETUTCDATE()) >= 75
   AND ServiceStatusID = 4


   BEGIN TRAN
   OPEN MY_CURSOR

   FETCH NEXT FROM MY_CURSOR INTO @ServiceID

   WHILE @@FETCH_STATUS = 0
   BEGIN 
	  EXEC USP_InsertServicesHistory @ServiceID, @HistoryBy

	  UPDATE Services 
	  SET ServiceStatusID = 10, DeletedOnUtc = GETUTCDATE()
	  WHERE ServiceID = @ServiceID
	  
	  FETCH NEXT FROM MY_CURSOR INTO @ServiceID

   END

   CLOSE MY_CURSOR
   DEALLOCATE MY_CURSOR
   COMMIT TRAN

END

