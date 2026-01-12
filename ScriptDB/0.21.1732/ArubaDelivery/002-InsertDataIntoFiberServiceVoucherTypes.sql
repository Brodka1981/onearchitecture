USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceVoucherTypes] WHERE FiberServiceVoucherTypeId = 1 AND Code = 'ArubaDrive')
	BEGIN
		INSERT INTO [dbo].[FiberServiceVoucherTypes]
				   ([FiberServiceVoucherTypeId], [Code])
			 VALUES
				   (1, 'ArubaDrive')
	END

IF NOT EXISTS (SELECT * FROM [dbo].[FiberServiceVoucherTypes] WHERE FiberServiceVoucherTypeId = 2 AND Code = 'Purilian')
	BEGIN
		INSERT INTO [dbo].[FiberServiceVoucherTypes]
				   ([FiberServiceVoucherTypeId], [Code])
			 VALUES
				   (2, 'Purilian')
	END