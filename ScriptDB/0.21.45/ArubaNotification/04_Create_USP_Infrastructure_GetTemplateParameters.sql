USE [ArubaNotification]

BEGIN TRAN

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'USP_Infrastructure_GetTemplateParameters')
	DROP PROCEDURE [dbo].[USP_Infrastructure_GetTemplateParameters]
GO


CREATE PROCEDURE [dbo].[USP_Infrastructure_GetTemplateParameters]	
	@NotificationId INT
AS
BEGIN

	SELECT [p].[ParameterName],[p].[IsMandatory],[p].[ParameterTypeID],[pt].[Description]
	  FROM [Parameters] p INNER JOIN [ParameterTypes] pt ON ([p].[ParameterTypeID] = [pt].[ParameterTypeID])
	 WHERE [NotificationID] = @NotificationId

END
GO

COMMIT TRAN
