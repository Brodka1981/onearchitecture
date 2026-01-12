USE [ArubaDelivery]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'FiberServiceEInvoicingOrderQueue')
BEGIN

    CREATE TABLE FiberServiceEInvoicingOrderQueue
    (
        QueueItemId INT IDENTITY(1,1) NOT NULL,
        OrderId INT NOT NULL,
        FiberServiceId INT NOT NULL,
        IsRenew BIT NOT NULL,
        InvoicePec NVARCHAR(255),
        SdiCode NVARCHAR(255),
        InvoiceCustomerType INT,
        InsertedOnUtc DATETIME NOT NULL,
        UpdatedOnUtc DATETIME,
        ProcessingId INT,
        ProcessingDetails NVARCHAR(MAX)
    CONSTRAINT PK_FiberServiceEInvoicingOrderQueue PRIMARY KEY CLUSTERED (QueueItemId ASC)
    )

END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'FiberServiceEInvoicingOrderQueue') AND [name] = 'FK_FiberServiceEInvoicingOrderQueue_FiberServices')
BEGIN
    ALTER TABLE FiberServiceEInvoicingOrderQueue WITH CHECK ADD CONSTRAINT FK_FiberServiceEInvoicingOrderQueue_FiberServices FOREIGN KEY(FiberServiceId)
    REFERENCES FiberServices(ServiceId)

    ALTER TABLE FiberServiceEInvoicingOrderQueue CHECK CONSTRAINT FK_FiberServiceEInvoicingOrderQueue_FiberServices
END
