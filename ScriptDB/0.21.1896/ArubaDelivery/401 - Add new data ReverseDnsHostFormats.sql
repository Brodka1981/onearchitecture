USE [ArubaDelivery]
GO


SET IDENTITY_INSERT ReverseDnsHostFormats ON

IF NOT EXISTS (SELECT 1 FROM ReverseDnsHostFormats WHERE HostFormatId = 1)
BEGIN
	INSERT INTO ReverseDnsHostFormats(HostFormatId, HostFormat, IsDefault)
	VALUES (1, 'host{3}-{2}-{1}-{0}.serverdedicati.aruba.it.', 1)
END

IF NOT EXISTS (SELECT 1 FROM ReverseDnsHostFormats WHERE HostFormatId = 2)
BEGIN
	INSERT INTO ReverseDnsHostFormats(HostFormatId, HostFormat, IsDefault)
	VALUES (2, '{3}.{2}.forpsi.net.', 0)
END

IF NOT EXISTS (SELECT 1 FROM ReverseDnsHostFormats WHERE HostFormatId = 3)
BEGIN
	INSERT INTO ReverseDnsHostFormats(HostFormatId, HostFormat, IsDefault)
	VALUES (3, 'host{3}-{2}-{1}-{0}.static.arubacloud.fr.', 0)
END

IF NOT EXISTS (SELECT 1 FROM ReverseDnsHostFormats WHERE HostFormatId = 4)
BEGIN
	INSERT INTO ReverseDnsHostFormats(HostFormatId, HostFormat, IsDefault)
	VALUES (4, 'host{3}-{2}-{1}-{0}.static.arubacloud.de.', 0)
END

IF NOT EXISTS (SELECT 1 FROM ReverseDnsHostFormats WHERE HostFormatId = 5)
BEGIN
	INSERT INTO ReverseDnsHostFormats(HostFormatId, HostFormat, IsDefault)
	VALUES (5, 'host{3}-{2}-{1}-{0}.static.arubacloud.com.', 0)
END

IF NOT EXISTS (SELECT 1 FROM ReverseDnsHostFormats WHERE HostFormatId = 6)
BEGIN
	INSERT INTO ReverseDnsHostFormats(HostFormatId, HostFormat, IsDefault)
	VALUES (6, 'host{3}-{2}-{1}-{0}.static.arubacloud.pl.', 0)
END

SET IDENTITY_INSERT ReverseDnsHostFormats OFF