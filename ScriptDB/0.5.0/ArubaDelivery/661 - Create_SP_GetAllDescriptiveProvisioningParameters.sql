SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllDescriptiveProvisioningParameters')
	DROP PROCEDURE dbo.[GetAllDescriptiveProvisioningParameters]
GO

CREATE PROCEDURE [dbo].[GetAllDescriptiveProvisioningParameters]
AS
BEGIN
	SELECT 
		[PrevisioningTypeID],
		[ParameterName]
	FROM dbo.ProvisioningParameters
	WHERE [IsDescriptive] = 1
END
GO
COMMIT
