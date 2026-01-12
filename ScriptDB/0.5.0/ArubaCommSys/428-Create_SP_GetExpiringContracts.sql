SET XACT_ABORT ON
BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetExpiringContracts')
    DROP PROCEDURE dbo.[GetExpiringContracts]
GO


CREATE PROCEDURE [dbo].[GetExpiringContracts]
	@BrandID INT,
	@ExpiryDate DATETIME
AS
BEGIN
	SELECT
		C.[ContractID],
		CU.SubjectCode CustomerCode,
		C.[Description],
		C.[ExpiresOnUtc],
		CU.[Username],
		CI.[Email]
	FROM [dbo].[COMM_Contracts] AS C
		INNER JOIN [dbo].[CUST_Subjects] AS CU ON CU.SubjectId = C.CustomerSubjectID
		INNER JOIN [dbo].[CUST_SubjectIdentities] AS CI ON CI.SubjectId = C.CustomerSubjectID AND CI.SubjectIdentityTypeId = 1
	WHERE 
		C.SupplierBrandID = @BrandID
		AND C.[ExpiresOnUtc] > GETUTCDATE()
		AND C.[ExpiresOnUtc] < @ExpiryDate
END






GO
COMMIT
GO
