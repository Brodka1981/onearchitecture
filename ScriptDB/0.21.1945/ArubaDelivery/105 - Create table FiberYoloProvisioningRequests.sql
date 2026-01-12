USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberYoloProvisioningRequests')
BEGIN

    CREATE TABLE FiberYoloProvisioningRequests
    (
        RequestId INT IDENTITY(1,1) NOT NULL,
        AdditionalServiceId INT NOT NULL,
        WorkOrderId INT NOT NULL,
        RequestFilename NVARCHAR(100) NULL,
        RequestSentOnUtc DATETIME NULL,
        ResultFilename NVARCHAR(100) NULL,
        ResultReceivedOnUtc DATETIME NULL,
        ResultSuccess BIT NULL,
        ResultReason NVARCHAR(255) NULL,
        ResultNotifiedOnUtc DATETIME NULL,
        ServiceNumber VARCHAR(50) NOT NULL,
        ActionTypeId INT NOT NULL,
        ActionDate DATETIME NOT NULL,
        ProcessingDate DATETIME NULL,
        BatchId VARCHAR(50) NULL
    CONSTRAINT PK_FiberYoloProvisioningRequests PRIMARY KEY CLUSTERED (RequestId ASC)
    )

END


IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberYoloProvisioningRequests') AND [name] = 'FK_FiberYoloProvisioningRequests_FiberServiceAdditionalServices')
BEGIN
    ALTER TABLE FiberYoloProvisioningRequests WITH CHECK ADD CONSTRAINT FK_FiberYoloProvisioningRequests_FiberServiceAdditionalServices FOREIGN KEY(AdditionalServiceId)
    REFERENCES FiberServiceAdditionalServices (FiberServiceAdditionalServiceId)

    ALTER TABLE FiberYoloProvisioningRequests CHECK CONSTRAINT FK_FiberYoloProvisioningRequests_FiberServiceAdditionalServices
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberYoloProvisioningRequests') AND [name] = 'FK_FiberYoloProvisioningRequests_FiberServiceWorkOrders')
BEGIN
    ALTER TABLE FiberYoloProvisioningRequests WITH CHECK ADD CONSTRAINT FK_FiberYoloProvisioningRequests_FiberServiceWorkOrders FOREIGN KEY(WorkOrderId)
    REFERENCES FiberServiceWorkOrders (FiberServiceWorkOrderId)

    ALTER TABLE FiberYoloProvisioningRequests CHECK CONSTRAINT FK_FiberYoloProvisioningRequests_FiberServiceWorkOrders
END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberYoloProvisioningRequests') AND [name] = 'FK_FiberYoloProvisioningRequests_FiberYoloProvisioningRequestActionTypes')
BEGIN
    ALTER TABLE FiberYoloProvisioningRequests WITH CHECK ADD CONSTRAINT FK_FiberYoloProvisioningRequests_FiberYoloProvisioningRequestActionTypes FOREIGN KEY(ActionTypeId)
    REFERENCES FiberYoloProvisioningRequestActionTypes (ActionTypeId)

    ALTER TABLE FiberYoloProvisioningRequests CHECK CONSTRAINT FK_FiberYoloProvisioningRequests_FiberYoloProvisioningRequestActionTypes
END


IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'FiberYoloProvisioningRequests') AND [name] = 'IX_FiberYoloProvisioningRequests_SingleActionType')
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX IX_FiberYoloProvisioningRequests_SingleActionType ON FiberYoloProvisioningRequests(ServiceNumber, ActionTypeId)
END
