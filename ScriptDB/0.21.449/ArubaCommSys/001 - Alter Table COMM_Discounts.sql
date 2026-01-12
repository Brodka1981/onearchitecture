use ArubaCommSys

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'AddDuration'
          AND Object_ID = Object_ID(N'dbo.COMM_Discounts'))
BEGIN    
	ALTER TABLE COMM_Discounts ADD AddDuration int null
END

GO

IF NOT EXISTS(SELECT 1 FROM sys.columns 
          WHERE Name = N'ApplyToOrder'
          AND Object_ID = Object_ID(N'dbo.COMM_Discounts'))
BEGIN    
	ALTER TABLE COMM_Discounts ADD ApplyToOrder bit NOT NULL DEFAULT(0)
END

GO