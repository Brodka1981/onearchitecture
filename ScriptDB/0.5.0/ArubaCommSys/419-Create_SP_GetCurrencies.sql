SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCurrencies')
    DROP PROCEDURE dbo.[GetCurrencies]
GO

CREATE procedure [dbo].[GetCurrencies]
As
Begin
	Select [CurrencyID], [CurrencyCode], [EnglishName]
	  FROM [dbo].[COMM_CURRENCIES]
END




GO
COMMIT
GO
