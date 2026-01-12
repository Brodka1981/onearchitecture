USE [ArubaDelivery]
GO

if((select count(id) from [dbo].[SpidIdentityTypes] where code='SPID_IDENTITY_UNDERAGE')=0)
BEGIN
	INSERT INTO [dbo].[SpidIdentityTypes]
			   ([Id],
			   [Code]
			   ,[Description])
		 VALUES
			   (4,
			   'SPID_IDENTITY_UNDERAGE',
			   'Aruba Id Minori')
END

GO


