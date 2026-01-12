USE [ArubaCommSys]
GO

DECLARE
@_VATRATEID INT = 1,
@_SELLERSUBJECTID INT = 1,
@_PRODUCTCATEGORYID INT,
@_CATEGORY_CODE NVARCHAR(30) = 'SPID_IDENTIFICATION' 


BEGIN TRAN

SELECT @_PRODUCTCATEGORYID = ProductCategoryID FROM COMM_ProductCategories WHERE ProductCategoryCode = @_CATEGORY_CODE

CREATE TABLE #_TEMPPRODUCT
(
	[ProductCode] VARCHAR(50),
	[Name] NVARCHAR(128),
	[VatRateID] INT,
	[SellerSubjectID] INT,
	[ProductCategoryID] INT,
	[DisplayName] NVARCHAR(128)
)

-- inserimento prodotti CIE
DECLARE @CIE_DisplayName NVARCHAR(128) = 'SPID Identification CIE'
INSERT INTO #_TEMPPRODUCT
VALUES 
    ('SPID_IDENTIFICATION_CIE', 'SPID Identification CIE', @_VATRATEID, @_SELLERSUBJECTID, @_PRODUCTCATEGORYID, @CIE_DisplayName)
    

-- Inserimento prodotti Tessera Sanitaria / CNS
DECLARE @CNS_DisplayName NVARCHAR(128) = 'Spid Identification CNS'
INSERT INTO #_TEMPPRODUCT
VALUES 
    ('SPID_IDENTIFICATION_TS_CNS', 'Spid Identification CNS', @_VATRATEID, @_SELLERSUBJECTID, @_PRODUCTCATEGORYID, @CNS_DisplayName)
    

-- Inserimento Firma Digitale
DECLARE @FD_DisplayName NVARCHAR(128) = 'Spid Identification Digital Signature'
INSERT INTO #_TEMPPRODUCT
VALUES
    ('SPID_IDENTIFICATION_SIGNATURE', 'Spid Identification Digital Signature', @_VATRATEID, @_SELLERSUBJECTID, @_PRODUCTCATEGORYID, @FD_DisplayName)
   
-- Inserimento Firma Remota
DECLARE @FR_DisplayName NVARCHAR(128) = 'Spid Identification Remote Signature'
INSERT INTO #_TEMPPRODUCT
VALUES 
    ('SPID_IDENTIFICATION_REMOTE_SIGNATURE', 'Spid Identification Remote Signature', @_VATRATEID, @_SELLERSUBJECTID, @_PRODUCTCATEGORYID, @FR_DisplayName)

-- Inserimento Spid
DECLARE @SPID_DisplayName NVARCHAR(128) = 'Spid Identification Spid Personal'
INSERT INTO #_TEMPPRODUCT
VALUES 
    ('SPID_IDENTIFICATION_SPID_IDENTITY_PERSONAL', 'Spid Identification Spid Personal', @_VATRATEID, @_SELLERSUBJECTID, @_PRODUCTCATEGORYID, @SPID_DisplayName)
		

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
			S.ProductCode,
			S.Name,
			@_VATRATEID,
			@_SELLERSUBJECTID, 
			@_PRODUCTCATEGORYID,
			S.DisplayName)
	WHEN MATCHED THEN
		UPDATE SET 
		T.[ProductCode] = S.[ProductCode], 
		T.[Name] = S.[Name], 
		T.[VatRateID] = S.[VatRateID], 
		T.[SellerSubjectID] = S.[SellerSubjectID], 
		T.[ProductCategoryID] = S.[ProductCategoryID], 
		T.[DisplayName] = S.[DisplayName];

DROP TABLE #_TEMPPRODUCT

select * from COMM_Products where ProductCategoryID=430

COMMIT TRAN
