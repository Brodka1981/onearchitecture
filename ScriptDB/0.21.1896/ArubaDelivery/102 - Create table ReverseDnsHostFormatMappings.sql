USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


IF NOT EXISTS (SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'ReverseDnsHostFormatMappings')
BEGIN

    CREATE TABLE ReverseDnsHostFormatMappings
    (
        HostFormatMappingId INT IDENTITY(1,1) NOT NULL,
        HostFormatId INT NOT NULL,
        Domain NVARCHAR(255)
    CONSTRAINT PK_ReverseDnsHostFormatMappings PRIMARY KEY CLUSTERED (HostFormatMappingId ASC)
    )

END

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE parent_object_id = OBJECT_ID(N'ReverseDnsHostFormatMappings') AND [name] = 'FK_ReverseDnsHostFormatMappings_ReverseDnsHostFormats')
BEGIN
    ALTER TABLE ReverseDnsHostFormatMappings WITH CHECK ADD CONSTRAINT FK_ReverseDnsHostFormatMappings_ReverseDnsHostFormats FOREIGN KEY(HostFormatId)
    REFERENCES ReverseDnsHostFormats (HostFormatId)

    ALTER TABLE ReverseDnsHostFormatMappings CHECK CONSTRAINT FK_ReverseDnsHostFormatMappings_ReverseDnsHostFormats
END