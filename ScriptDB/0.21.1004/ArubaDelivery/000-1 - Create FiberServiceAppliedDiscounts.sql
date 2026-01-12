USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceAppliedDiscounts')
BEGIN

	CREATE TABLE FiberServiceAppliedDiscounts(
		FiberServiceId INT NOT NULL,
		DiscountCode VARCHAR(50) NOT NULL,
		AppliedDuration INT NULL,
	CONSTRAINT [PK_FiberServiceAppliedDiscounts] PRIMARY KEY CLUSTERED (FiberServiceId, DiscountCode)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE FiberServiceAppliedDiscounts WITH CHECK ADD CONSTRAINT FK_FiberServiceAppliedDiscounts_FiberServices FOREIGN KEY(FiberServiceId)
	REFERENCES FiberServices(ServiceId)

	ALTER TABLE FiberServiceAppliedDiscounts CHECK CONSTRAINT FK_FiberServiceAppliedDiscounts_FiberServices

END