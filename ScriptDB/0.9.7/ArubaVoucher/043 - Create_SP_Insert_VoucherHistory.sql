SET XACT_ABORT ON
BEGIN TRAN

USE [ArubaVoucher]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'Insert_VoucherHistory')
	DROP PROCEDURE dbo.Insert_VoucherHistory
GO

CREATE PROCEDURE [dbo].Insert_VoucherHistory 
  @VoucherID int,
  @VoucherJSON varchar(max),
  @HistorizedOnUtc datetime,
  @HistorizedBy varchar(100),
  @ID int OUT
AS 
  BEGIN

   INSERT dbo.VoucherHistory(
     dbo.VoucherHistory.VoucherID, 
     dbo.VoucherHistory.VoucherJSON, 
     dbo.VoucherHistory.HistorizedOnUtc, 
     dbo.VoucherHistory.HistorizedBy)
     VALUES (
      @VoucherID,
      @VoucherJSON,
      @HistorizedOnUtc,
      @HistorizedBy)
      
    SELECT @ID = scope_identity()

  END

GO
COMMIT