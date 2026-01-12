USE [ArubaVoucher]
GO
CREATE OR ALTER PROCEDURE [dbo].[Delete_VoucherUseItem]
@ID uniqueidentifier,
@UseID uniqueidentifier
AS
BEGIN

delete dbo.VoucherUseItem
   where ( @ID is not null or @UseID is not null)
   and ( @ID is null or ID = @ID)
   and ( @UseID is null or UseID = @UseID)

END