SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'DeleteOrUpdate_VoucherUseCount')
	DROP PROCEDURE dbo.DeleteOrUpdate_VoucherUseCount
GO

CREATE PROCEDURE [dbo].DeleteOrUpdate_VoucherUseCount 
  @VoucherID int
AS 
  BEGIN

	declare @currentNumberOfUses int
   
   set @currentNumberOfUses = 
   (
		select CurrentNumberOfUses  from  dbo.VoucherUseCount
		where VoucherID = @VoucherID
	);
	
	if @currentNumberOfUses = 1
   
		begin
	
			delete dbo.VoucherUseCount 
			where VoucherID = @VoucherID;
			  
		end
		
	else
	
		begin
			 
		    update dbo.VoucherUseCount
			set CurrentNumberOfUses = CurrentNumberOfUses - 1
			where VoucherID = @VoucherID;
	
		end	
	

  END

GO

COMMIT