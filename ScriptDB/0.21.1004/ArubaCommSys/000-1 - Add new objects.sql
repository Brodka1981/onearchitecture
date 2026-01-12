USE [ArubaCommSys]
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'COMM_Discounts') AND [name] = 'RecurringApplicabilityDuration')
BEGIN
	ALTER TABLE COMM_Discounts ADD RecurringApplicabilityDuration INT NULL
END