SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetProvinces')
    DROP PROCEDURE dbo.[GetProvinces]
GO

CREATE procedure [dbo].[GetProvinces]
	@IsoCodes nvarchar(2000)
As
Begin

	Declare @selectAll int
	Set @selectAll = 0

	if @IsoCodes is null or @IsoCodes = ''
	Begin
		Set @selectAll = 1
	end

	Select * 
	  from [dbo].[CUST_Provinces]
	 where CountryID in (
						 Select CountryID
						   From [dbo].[CUST_Countries]
						  Where CHARINDEX(IsoCode, @IsoCodes) > 0 or (1=@selectAll)
						)

End




GO
COMMIT
GO
