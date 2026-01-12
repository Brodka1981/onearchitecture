Use ArubaDelivery
GO
 
SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
SET ANSI_PADDING ON
GO
 
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SslCertificateTypes]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[SslCertificateTypes](
        [SslCertificateTypeID] [INT] IDENTITY NOT NULL PRIMARY KEY,
        [SslCertificateTypeDesc] [NVARCHAR](100), 
	[SslCertificateTypeShortname] [NVARCHAR](100))

INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Domain Validation Single domain','DV SD');
INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Domain Validation SAN','DV SAN');
INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Domain Validation Wildcard','DV wildcard');

INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Organization Validation Single domain','OV SD');
INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Organization Validation SAN','OV SAN');
INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Organization Validation Wildcard','OV wildcard');

INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Extended Validation Single domain','EV SD');
INSERT INTO SslCertificateTypes (SslCertificateTypeDesc,SslCertificateTypeShortname) VALUES ('Extended Validation SAN','EV SAN');

END
GO


GO

