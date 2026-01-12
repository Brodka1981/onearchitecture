SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCityByCode')
    DROP PROCEDURE dbo.[GetCityByCode]
GO

CREATE procedure [dbo].[GetCityByCode]
	@Code varchar(64)
as
Begin

	select * from [dbo].[CUST_Cities] where code = @Code

END




GO
COMMIT
GO
