USE [ArubaCommSys]

SET XACT_ABORT ON
BEGIN TRAN

IF EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSNR' AND SellerSubjectID = 1) 
	UPDATE [dbo].[COMM_Products]
	SET [Name] = 'Storage silver non replicato (GB)', [DisplayName] = 'Storage silver non replicato (GB)'
	WHERE ProductCode = 'CLDPRVSSNR' AND SellerSubjectID = 1

IF EXISTS(SELECT TOP 1 1 AS 'X' FROM [dbo].[COMM_Products] WHERE ProductCode = 'CLDPRVSSR' AND SellerSubjectID = 1) 
	UPDATE [dbo].[COMM_Products]
	SET [Name] = 'Storage silver replicato (GB)', [DisplayName] = 'Storage silver replicato (GB)'
	WHERE ProductCode = 'CLDPRVSSR' AND SellerSubjectID = 1

COMMIT