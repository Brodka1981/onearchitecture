USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceBillingRates WHERE Code = 'STANDARD')
BEGIN
    INSERT INTO FiberServiceBillingRates (RateId, Code, [Description], OrderVatRate, OrderVatRateCode, DiscountContext, IsStandard)
    VALUES (1, 'STANDARD', 'Standard billing rates', 0.22, '22', NULL, 1)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceBillingRates WHERE Code = 'DISABILITIES_22')
BEGIN
    INSERT INTO FiberServiceBillingRates (RateId, Code, [Description], OrderVatRate, OrderVatRateCode, DiscountContext, IsStandard)
    VALUES (2, 'DISABILITIES_22', '50% discount and standard VAT for people with disabilities', 0.22, '22', '@BILLING:DISABILITIES', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceBillingRates WHERE Code = 'DISABILITIES_4')
BEGIN
    INSERT INTO FiberServiceBillingRates (RateId, Code, [Description], OrderVatRate, OrderVatRateCode, DiscountContext, IsStandard)
    VALUES (3, 'DISABILITIES_4', '50% discount and 4% VAT for people with disabilities', 0.04, 'I4', '@BILLING:DISABILITIES', 0)
END
