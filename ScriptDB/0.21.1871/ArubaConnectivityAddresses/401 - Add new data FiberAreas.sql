USE ArubaConnectivityAddresses
GO


IF NOT EXISTS (SELECT 1 FROM FiberAreas WHERE AreaId = 3)
BEGIN
    INSERT INTO FiberAreas (AreaId, Code)
    VALUES (3, 'I1G')
END