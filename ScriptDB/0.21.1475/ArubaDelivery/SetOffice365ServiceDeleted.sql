USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[SetOffice365ServiceDeleted]    Script Date: 12/05/2023 12:12:14 ******/
DROP PROCEDURE [dbo].[SetOffice365ServiceDeleted]
GO

/****** Object:  StoredProcedure [dbo].[SetOffice365ServiceDeleted]    Script Date: 12/05/2023 12:12:14 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT TOP 1 1 FROM sys.objects WHERE  type = 'P' AND NAME = 'SetOffice365ServiceDeleted')
  DROP PROCEDURE [dbo].[SetOffice365ServiceDeleted]
GO

CREATE PROCEDURE [dbo].[SetOffice365ServiceDeleted]
@GracePeriod int
AS
BEGIN

   DECLARE @HistoryBy VARCHAR(50) = 'SetOffice365ServiceDeleted' 
   DECLARE @ServiceID int
   DECLARE @OrderID int
   DECLARE @GracePeriodValue int

IF @GracePeriod IS NOT NULL AND LEN(@GracePeriod) > 0
    set @GracePeriodValue= @GracePeriod
ELSE
   set @GracePeriodValue= 90


   DECLARE MY_CURSOR CURSOR 
	  LOCAL STATIC READ_ONLY FORWARD_ONLY
   FOR 
   SELECT DISTINCT ServiceId, OrderID
   FROM Services
   WHERE ProvisioningTypeID = 3 
   AND DATEDIFF(DAY,SuspendedOnUtc,GETUTCDATE()) >= @GracePeriodValue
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


