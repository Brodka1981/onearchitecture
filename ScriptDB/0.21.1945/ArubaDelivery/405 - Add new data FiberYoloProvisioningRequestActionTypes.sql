USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberYoloProvisioningRequestActionTypes WHERE ActionTypeId = 1)
BEGIN
    INSERT INTO FiberYoloProvisioningRequestActionTypes(ActionTypeId, Code, [Description])
    VALUES (1, 'A', 'Activation')
END

IF NOT EXISTS (SELECT 1 FROM FiberYoloProvisioningRequestActionTypes WHERE ActionTypeId = 2)
BEGIN
    INSERT INTO FiberYoloProvisioningRequestActionTypes(ActionTypeId, Code, [Description])
    VALUES (2, 'D', 'Deactivation')
END