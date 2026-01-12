USE [ArubaDelivery]



IF NOT EXISTS(SELECT * FROM sys.indexes WHERE name = 'IDX_SslCertificateToRevoke_ ServiceId_Uninstalling' AND object_id = OBJECT_ID('SslCertificateToRevoke'))
    BEGIN
		PRINT 'Non esiste indice, lo creo'
		CREATE NONCLUSTERED INDEX [IDX_SslCertificateToRevoke_ ServiceId_Uninstalling] ON [dbo].[SslCertificateToRevoke]
		(
			[ServiceId_Uninstalling] ASC
		)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON)
    END