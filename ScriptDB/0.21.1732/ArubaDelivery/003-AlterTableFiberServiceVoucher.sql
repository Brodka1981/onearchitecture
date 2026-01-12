USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * 
  FROM   sys.columns 
  WHERE  object_id = OBJECT_ID(N'[dbo].[FiberServiceVoucher]') 
         AND name = 'FiberServiceVoucherTypeId')
BEGIN
 ALTER TABLE FiberServiceVoucher ADD FiberServiceVoucherTypeId INT NOT NULL CONSTRAINT DF_FiberServiceVoucherTypeId DEFAULT (1)

 ALTER TABLE [dbo].[FiberServiceVoucher]  WITH CHECK ADD  CONSTRAINT [FK_FiberServiceVoucher_FiberServiceVoucherTypes] FOREIGN KEY(FiberServiceVoucherTypeId)
 REFERENCES [dbo].[FiberServiceVoucherTypes] ([FiberServiceVoucherTypeId])

 ALTER TABLE [dbo].[FiberServiceVoucher] CHECK CONSTRAINT [FK_FiberServiceVoucher_FiberServiceVoucherTypes]
END
