SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPhonePrefixes')
    DROP PROCEDURE dbo.[GetPhonePrefixes]
GO

CREATE procedure [dbo].[GetPhonePrefixes]
As
Begin

	SELECT [PhonePrefix]	  
	  FROM [dbo].[CUST_Countries]
	  order by LEN(PhonePrefix) desc

END




GO
COMMIT
GO
