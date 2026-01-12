SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'IsAnyCountry')
    DROP PROCEDURE dbo.[IsAnyCountry]
GO

CREATE procedure [dbo].[IsAnyCountry]
	@IsoCode varchar(64),
	@IsExists bit output
as
begin
	If exists (select 1 from [dbo].[CUST_Countries] where [IsoCode] = @IsoCode)
		set @IsExists=1
	Else
		set @IsExists=0
end




GO
COMMIT
GO
