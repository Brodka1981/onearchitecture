USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'IsProviderActivationWithinSla')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD IsProviderActivationWithinSla BIT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'IsArubaActivationWithinSla')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD IsArubaActivationWithinSla BIT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'IsPerformanceMeasurable')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD IsPerformanceMeasurable BIT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'ActivationDurationDays')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD ActivationDurationDays INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'ProviderPerformance')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD ProviderPerformance INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'NetPerformance')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD NetPerformance INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'ProviderSuspensionDays')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD ProviderSuspensionDays INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'OloSuspensionDays')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD OloSuspensionDays INT NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('FiberServiceMetrics') AND [name] = 'OloDacDelayDays')
BEGIN
    ALTER TABLE FiberServiceMetrics ADD OloDacDelayDays INT NULL
END
