SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteOrUpdate_VoucherLoginUseCount')
	DROP PROCEDURE dbo.DeleteOrUpdate_VoucherLoginUseCount
GO

CREATE PROCEDURE [dbo].DeleteOrUpdate_VoucherLoginUseCount
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @Username nvarchar(100)
AS 
  BEGIN

   declare @currentNumberOfUses int
   
   set @currentNumberOfUses = 
   (
	   select VoucherLoginUseCount.CurrentNumberOfUses 
	   from VoucherLoginUseCount
	   where VoucherID = @VoucherID
	   and CompanyCode = @CompanyCode
	   and Username = @Username
	)
   
   if @currentNumberOfUses = 1
   
		begin
			
			delete dbo.VoucherLoginUseCount 
			where VoucherID = @VoucherID
		   and CompanyCode = @CompanyCode
		   and Username = @Username
		   
		end
		
	else
	
		begin
		
			update dbo.VoucherLoginUseCount
			set CurrentNumberOfUses = CurrentNumberOfUses - 1
			where VoucherID = @VoucherID
		   and CompanyCode = @CompanyCode
		   and Username = @Username
			
		  end
	
	
  END

GO
COMMIT