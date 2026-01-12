SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetCityByName')
    DROP PROCEDURE dbo.[GetCityByName]
GO

CREATE procedure [dbo].[GetCityByName]
	@Name varchar(512)
as
Begin
	select * from [dbo].[CUST_Cities] where NameEnglish = @Name
END




GO
COMMIT
GO
