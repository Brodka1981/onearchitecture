SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrUpdate_VoucherUseCount')
	DROP PROCEDURE dbo.InsertOrUpdate_VoucherUseCount
GO

CREATE PROCEDURE [dbo].InsertOrUpdate_VoucherUseCount 
  @ID uniqueidentifier,
  @VoucherID int
AS 
  BEGIN

	declare @voucherUseCountID uniqueidentifier
   
   set @voucherUseCountID = 
   (
		select  ID  from dbo.VoucherUseCount
		where VoucherID = @VoucherID
	);
	
	if @voucherUseCountID is null
   
		begin
	
			INSERT dbo.VoucherUseCount(
			 dbo.VoucherUseCount.ID, 
			 dbo.VoucherUseCount.VoucherID, 
			 dbo.VoucherUseCount.CurrentNumberOfUses)
			 VALUES (
			  @ID, 
			  @VoucherID,
			  1);
			  
		end
		
	else
	
		begin
			 
		   update dbo.VoucherUseCount
			set CurrentNumberOfUses = CurrentNumberOfUses + 1
			where ID = @voucherUseCountID;
	
		end	
	

  END

GO

COMMIT