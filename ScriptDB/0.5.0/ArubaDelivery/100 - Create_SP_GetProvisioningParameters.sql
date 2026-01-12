SET XACT_ABORT ON
BEGIN TRAN

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProvisioningParameters')
	DROP PROCEDURE dbo.[GetProvisioningParameters]
GO

CREATE PROCEDURE [dbo].[GetProvisioningParameters]
	@ProvisioningTypeID INT
AS
BEGIN
	SELECT
		P.PrevisioningTypeID,
		P.ParameterName,
		T.ParameterTypeID,
		T.Name,
		P.IsUserSpecified,
		U.UoMID,
		U.Abbrevation,
		U.EnglishName
	FROM
		dbo.ProvisioningParameters AS P
		LEFT JOIN dbo.ParameterTypes AS T ON P.ParameterTypeID = T.ParameterTypeID
		LEFT JOIN dbo.UoM AS U ON P.UoMID = U.UoMID
	WHERE
		P.PrevisioningTypeID = @ProvisioningTypeID
END
GO
COMMIT