USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServices') AND [name] = 'BillingRateId')
BEGIN
    ALTER TABLE FiberServices ADD BillingRateId INT NULL -- CHANGE TO NOT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServices') AND [name] = 'FK_FiberServices_FiberServiceBillingRates')
BEGIN
    ALTER TABLE FiberServices WITH CHECK ADD CONSTRAINT FK_FiberServices_FiberServiceBillingRates FOREIGN KEY(BillingRateId)
    REFERENCES FiberServiceBillingRates(RateId)

    ALTER TABLE FiberServices CHECK CONSTRAINT FK_FiberServices_FiberServiceBillingRates
END
