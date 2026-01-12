SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetAllProvisioningParameters')
	DROP PROCEDURE dbo.[GetAllProvisioningParameters]
GO

CREATE PROCEDURE [dbo].[GetAllProvisioningParameters]
AS
BEGIN
	SELECT [PrevisioningTypeID],[ParameterName],[ParameterTypeID],
		   [IsUserSpecified],[UoMID],
		   [IsDescriptive],[CopyEverywhere],[IsMandatory]
	FROM dbo.ProvisioningParameters
END
GO
COMMIT