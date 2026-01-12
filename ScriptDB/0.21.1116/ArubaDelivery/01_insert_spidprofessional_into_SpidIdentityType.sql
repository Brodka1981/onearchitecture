USE [ArubaDelivery]
GO

if((select count(id) from [dbo].[SpidIdentityTypes] where code='SPID_IDENTITY_PROFESSIONAL')=0)
BEGIN
	INSERT INTO [dbo].[SpidIdentityTypes]
			   ([Id],
			   [Code]
			   ,[Description])
		 VALUES
			   (3,
			   'SPID_IDENTITY_PROFESSIONAL',
			   'SPID Identity Professional')
END

GO


