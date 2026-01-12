USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 10)
BEGIN
    INSERT INTO FiberServiceAdditionalServiceTypes (FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
    VALUES (10, 'Yolo Cyber Security Plus', 'FIBER_YOLO_CYBERSECPLUS', 0)
END

IF NOT EXISTS (SELECT 1 FROM FiberServiceAdditionalServiceTypes WHERE FiberServiceAdditionalServiceTypeId = 11)
BEGIN
    INSERT INTO FiberServiceAdditionalServiceTypes (FiberServiceAdditionalServiceTypeId, [Description], ProductCode, IsExtraBandwidth)
    VALUES (11, 'Yolo Home Assistance', 'FIBER_YOLO_HOMEASSISTANCE', 0)
END