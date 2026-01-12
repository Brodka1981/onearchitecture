USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM FiberServiceOrderCustomerTypes 
                   WHERE Name = 'Customer')
   BEGIN
       
	 INSERT INTO [dbo].[FiberServiceOrderCustomerTypes]
           ([FiberServiceOrderCustomerTypeId]
           ,[Name])
     VALUES
           (1
           ,'Customer')

   END

IF NOT EXISTS (SELECT * FROM FiberServiceOrderCustomerTypes 
                   WHERE Name = 'Employee')
   BEGIN
       
	 INSERT INTO [dbo].[FiberServiceOrderCustomerTypes]
           ([FiberServiceOrderCustomerTypeId]
           ,[Name])
     VALUES
           (2
           ,'Employee')

   END