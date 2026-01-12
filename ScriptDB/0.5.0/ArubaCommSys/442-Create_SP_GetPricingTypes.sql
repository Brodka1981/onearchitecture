SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPricingTypes')
    DROP PROCEDURE dbo.[GetPricingTypes]
GO

CREATE procedure [dbo].[GetPricingTypes]
As
Begin

	Select COMM_PricingTypes.* from dbo.COMM_PricingTypes
	order by COMM_PricingTypes.PricingTypeID

END




GO
COMMIT
GO
