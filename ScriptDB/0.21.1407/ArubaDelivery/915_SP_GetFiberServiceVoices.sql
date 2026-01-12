USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceVoices')
    DROP PROCEDURE [dbo].[GetFiberServiceVoices]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceVoices]
	@AssignedPhoneNumber VARCHAR(50)
AS
BEGIN
	SET NOCOUNT ON;

	SELECT fsv.FiberServiceAdditionalServiceId,
			fsas.FiberServiceId
		FROM FiberServiceVoices fsv
		JOIN FiberServiceAdditionalServices fsas ON fsas.FiberServiceAdditionalServiceId = fsv.FiberServiceAdditionalServiceId
		WHERE 1=1
			AND (@AssignedPhoneNumber IS NULL OR fsv.AssignedPhoneNumber = @AssignedPhoneNumber)
END
GO
