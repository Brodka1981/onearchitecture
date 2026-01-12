USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetFiberServiceActivationBillingTypes')
    DROP PROCEDURE [dbo].[GetFiberServiceActivationBillingTypes]
GO

CREATE PROCEDURE [dbo].[GetFiberServiceActivationBillingTypes]
AS
BEGIN

	SELECT
        FiberServiceActivationBillingTypeId,
		Code,
		[Description],
		MainProductCode,
		ExtraProductCode
	FROM FiberServiceActivationBillingTypes

END