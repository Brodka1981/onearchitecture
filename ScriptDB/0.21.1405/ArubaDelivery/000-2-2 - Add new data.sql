USE [ArubaDelivery]
GO

-- ServiceCustomerDocumentMISEStatuses

IF NOT EXISTS (SELECT 1 FROM ServiceCustomerDocumentMISEStatuses WHERE ServiceCustomerDocumentMISEStatusId = 9)
  INSERT INTO ServiceCustomerDocumentMISEStatuses(ServiceCustomerDocumentMISEStatusId, [Name]) VALUES (9, 'Voucher Suspended by Infratel')