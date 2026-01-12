USE [ArubaDelivery]
GO


UPDATE FiberYoloCyberSecurityServices
SET 
    SerialNumber1 = LEFT(SerialNumber1, 50),
    SerialNumber2 = LEFT(SerialNumber2, 50)
GO

ALTER TABLE FiberYoloCyberSecurityServices ALTER COLUMN SerialNumber1 NVARCHAR(50) NOT NULL
ALTER TABLE FiberYoloCyberSecurityServices ALTER COLUMN SerialNumber2 NVARCHAR(50) NULL