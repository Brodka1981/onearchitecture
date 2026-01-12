USE [ArubaDelivery]
GO

IF NOT EXISTS (SELECT * FROM [dbo].[ServiceStatuses] WHERE ServiceStatusID = 28)
BEGIN
    INSERT INTO [dbo].[ServiceStatuses] ([ServiceStatusID], [Name])
    VALUES (28, 'InApproval')
END
GO