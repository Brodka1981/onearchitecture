USE [ArubaVoucher]
GO
CREATE OR ALTER PROCEDURE [dbo].[Delete_VoucherUseItem]
@ID uniqueidentifier,
@UseID uniqueidentifier
AS
BEGIN

delete dbo.VoucherUseItem
where ( @ID is not null and ID = @ID)
and ( @UseID is not null and UseID = @UseID)

END