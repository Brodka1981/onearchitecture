USE [ArubaDelivery]
GO


IF NOT EXISTS (SELECT 1 FROM FiberServiceIdentityDocumentTypes)
BEGIN
    INSERT INTO FiberServiceIdentityDocumentTypes(DocumentTypeId, [Name])
    VALUES
        (1, 'IdentityCard'),
        (2, 'Passport'),
        (3, 'DrivingLicense')
END
