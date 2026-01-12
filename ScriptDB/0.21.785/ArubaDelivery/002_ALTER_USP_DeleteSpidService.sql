USE [ArubaDelivery]
GO

IF ( 
    EXISTS ( SELECT 1 FROM sys.procedures WHERE [name] = 'DeleteSpidService' )
    OR
    EXISTS ( SELECT 1 FROM sys.objects WHERE [name] = 'DeleteSpidService' AND [type] = 'P' )
)
BEGIN
    DROP PROCEDURE [dbo].[DeleteSpidService]
END

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DeleteSpidService]
(
	@ServiceID INT,
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
)
AS
BEGIN

IF @ServiceID IS NULL BEGIN		
	SET @errorDesc = 'ServiceID is null. You must specify one to remove the service.'
	SET @returnValue = -1
	RETURN
END

          -- Save actual in history
          EXEC USP_InsertServicesHistory @ServiceID, 'DeleteSpidService'

        UPDATE [ArubaDelivery].[dbo].[Services]
           SET [ServiceStatusID] = 10,			
               [DeletedOnUtc] = GETDATE()
         WHERE [ServiceID] = @ServiceID

SET @returnValue = 1

END
GO
