USE [ArubaDelivery]
GO

IF COL_LENGTH('FiberServices', 'FiberServiceOrderCustomerTypeId') IS NULL
BEGIN
    ALTER TABLE FiberServices
    ADD [FiberServiceOrderCustomerTypeId] INT NOT NULL DEFAULT 1
END

IF NOT EXISTS (SELECT * FROM sys.objects o WHERE o.object_id = object_id(N'[dbo].[FK_FiberServices_FiberServiceOrderCustomerTypes]') AND OBJECTPROPERTY(o.object_id, N'IsForeignKey') = 1)
BEGIN
    ALTER TABLE [dbo].[FiberServices] WITH CHECK ADD CONSTRAINT [FK_FiberServices_FiberServiceOrderCustomerTypes] FOREIGN KEY([FiberServiceOrderCustomerTypeId]) REFERENCES [dbo].[FiberServiceOrderCustomerTypes] ([FiberServiceOrderCustomerTypeId])
END