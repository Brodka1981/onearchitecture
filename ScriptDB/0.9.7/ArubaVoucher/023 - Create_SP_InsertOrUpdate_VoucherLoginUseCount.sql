SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'InsertOrUpdate_VoucherLoginUseCount')
	DROP PROCEDURE dbo.InsertOrUpdate_VoucherLoginUseCount
GO

CREATE PROCEDURE [dbo].InsertOrUpdate_VoucherLoginUseCount
  @ID uniqueidentifier,
  @VoucherID int,
  @CompanyCode nvarchar(100),
  @Username nvarchar(100)
AS 
  BEGIN

   declare @voucherLoginUseID uniqueidentifier
   
   set @voucherLoginUseID = 
   (
		select  ID  from VoucherLoginUseCount
		where VoucherID = @VoucherID
		and CompanyCode = @CompanyCode 
		and Username = @Username
	);
   
   if @voucherLoginUseID is null
   
	begin
		INSERT dbo.VoucherLoginUseCount(
		 dbo.VoucherUse.ID, 
		 dbo.VoucherUse.VoucherID, 
		 dbo.VoucherUse.CompanyCode, 
		 dbo.VoucherUse.Username, 
		 dbo.VoucherUse.CurrentNumberOfUses)
		 VALUES (
		  @ID, 
		  @VoucherID, 
		  @CompanyCode, 
		  @Username, 
		  1);
		end
		
	else
	
		begin
			update dbo.VoucherLoginUseCount
			set CurrentNumberOfUses = CurrentNumberOfUses + 1
			where ID = @voucherLoginUseID;
		  end
	
	
  END

GO
COMMIT