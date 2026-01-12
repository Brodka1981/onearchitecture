USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'UpdateSubConservationServicesDocFlyImportServiceId')
	DROP PROCEDURE [dbo].[UpdateSubConservationServicesDocFlyImportServiceId]
GO

CREATE PROCEDURE [dbo].[UpdateSubConservationServicesDocFlyImportServiceId]
	@UserName varchar(150),	
	@ServiceId INT,	
	@errorDesc NVARCHAR(MAX) OUT,
	@returnValue INT OUT
AS
BEGIN

	SET NOCOUNT ON
	

	IF NOT EXISTS(SELECT * FROM [SubConservationServicesDocFlyImport] WHERE [UserName] = @UserName) BEGIN
		SET @errorDesc = 'UserName does not exist.'
		SET @returnValue = -1
		RETURN
	END

	
	
	BEGIN TRY

	 UPDATE		[SubConservationServicesDocFlyImport]
		SET		[ServiceId] = @ServiceId
	  WHERE		[UserName] = @UserName
	

		SET @errorDesc = ''
		SET @returnValue = 1

		
	END TRY
	BEGIN CATCH
	
		DECLARE @ErrorMessage NVARCHAR(4000), @ErrorSeverity INT, @ErrorState INT;
		SELECT @ErrorMessage = ERROR_MESSAGE(), @ErrorSeverity = ERROR_SEVERITY(), @ErrorState = ERROR_STATE();
		RAISERROR (@ErrorMessage, @ErrorSeverity, @ErrorState);

	END CATCH

END

GO


