USE [ArubaDelivery]
GO

-- ServiceCustomerDocumentMISEStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 8)
  INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name]) VALUES (8, 'Processing last documents')