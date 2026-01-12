SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SearchCustomers')
    DROP PROCEDURE dbo.[SearchCustomers]
GO

CREATE procedure [dbo].[SearchCustomers]	
    @FiscalCode nvarchar(50),
	@VatNumber nvarchar(50),
	@Email nvarchar(255)
as
Begin
		
		--Declare @CustomerIds table (CustomerId int)
		
		--Insert INTO @CustomerIds
		Select Email 
		from dbo.CUST_SubjectIdentities
		where FiscalCode = @FiscalCode OR
		VatNumber1 = @VatNumber OR
		VatNumber2 = @VatNumber Or
		Email = @Email
		Group By Email
		
		--Select Email
		--FROM CUST_CustomerIdentities
		--Where CustomerId IN (
		--	Select CustomerId
		--	from @CustomerIds
		--)
					  
end




GO
COMMIT
GO
