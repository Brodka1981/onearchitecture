USE [ArubaCommSys]
GO

DECLARE 
@_PRODUCTCODE NVARCHAR(30) = 'SPID_IDENTITY_PROFESSIONAL',
@_PRODUCTNAME NVARCHAR(30) = 'Spid Identity Professional',
@_VATRATEID INT = 1,
@_SELLERSUBJECTID INT = 1,
@_PRODUCTCATEGORYID INT = 425,
@_PRODUCTDISPLAYNAME NVARCHAR(30) = 'Spid Identity Professional'

BEGIN TRAN

CREATE TABLE #_TEMPPRODUCT
(
	[ProductCode] VARCHAR(50),
	[Name] NVARCHAR(128),
	[VatRateID] INT,
	[SellerSubjectID] INT,
	[ProductCategoryID] INT,
	[DisplayName] NVARCHAR(128)
)

-- SPID_IDENTITY_PROFESSIONAL	
INSERT INTO #_TEMPPRODUCT
VALUES (@_PRODUCTCODE, @_PRODUCTNAME, @_VATRATEID, @_SELLERSUBJECTID, @_PRODUCTCATEGORYID, @_PRODUCTDISPLAYNAME)

--//////--- Inserimento o aggiornamento prodotto --//////--- 
MERGE [dbo].[COMM_Products] AS T
	USING  #_TEMPPRODUCT AS S
	ON S.[ProductCode] = T.[ProductCode]
	WHEN NOT MATCHED THEN
		INSERT (
			[ProductCode],
			[Name],
			[VatRateID],
			[SellerSubjectID],
			[ProductCategoryID],
			[DisplayName])
		VALUES (
			@_PRODUCTCODE,
			@_PRODUCTNAME, 
			@_VATRATEID,
			@_SELLERSUBJECTID, 
			@_PRODUCTCATEGORYID,
			@_PRODUCTDISPLAYNAME)
	WHEN MATCHED THEN
		UPDATE SET T.[ProductCode] = S.[ProductCode], T.[Name] = S.[Name], T.[VatRateID] = S.[VatRateID], T.[SellerSubjectID] = S.[SellerSubjectID], T.[ProductCategoryID] = S.[ProductCategoryID], T.[DisplayName] = S.[DisplayName];

DROP TABLE #_TEMPPRODUCT

COMMIT TRAN
