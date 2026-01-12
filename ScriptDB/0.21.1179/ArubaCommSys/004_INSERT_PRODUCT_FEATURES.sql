USE [ArubaCommSys]
GO

DECLARE 
@_PRODUCTCODE_SPIDMINORI VARCHAR(50) = 'SPID_IDENTITY_UNDERAGE',

@_PRODUCTID_SPIDMINORI INT

BEGIN TRAN

SELECT @_PRODUCTID_SPIDMINORI = ProductID FROM COMM_Products WHERE ProductCode = @_PRODUCTCODE_SPIDMINORI

CREATE TABLE #_TEMPPRODUCTFEATURES
(
	[ProductID] INT NULL,
	[ProductVariantID] INT NULL,
	[ProductFeatureCode] VARCHAR(50),
	[Name] NVARCHAR(128),
	[Value] NVARCHAR(128),
	[UnitOfMeasurementID] INT
)

-- FIRST_PURCHASE_DEFAULT_DURATION	
INSERT INTO #_TEMPPRODUCTFEATURES
VALUES (@_PRODUCTID_SPIDMINORI, NULL, 'FIRST_PURCHASE_DEFAULT_DURATION', 'default duration spid underage', 1, 10)

-- MAX_OTP_OF_SAME_TYPE	
INSERT INTO #_TEMPPRODUCTFEATURES
VALUES (@_PRODUCTID_SPIDMINORI, NULL, 'MAX_OTP_OF_SAME_TYPE', 'numero massimo di otp fisiche dello stesso tipo', 1, 10)

-- MAX_L3_OF_SAME_TYPE	
INSERT INTO #_TEMPPRODUCTFEATURES
VALUES (@_PRODUCTID_SPIDMINORI, NULL, 'MAX_L3_OF_SAME_TYPE', 'numero massimo di associazioni L3 dello stesso tip', 2, 10)


--//////--- Inserimento o aggiornamento prodotto --//////--- 
MERGE [dbo].[COMM_ProductFeatures] AS T
	USING  #_TEMPPRODUCTFEATURES AS S
	ON S.[ProductID] = T.[ProductID]
    AND S.[ProductFeatureCode] = T.[ProductFeatureCode]
	WHEN NOT MATCHED THEN
		INSERT (
			[ProductID],
			[ProductVariantID],
			[ProductFeatureCode],
			[Name],
			[Value],
			[UnitOfMeasurementID])
		VALUES (
			S.[ProductID],
			S.[ProductVariantID], 
			S.[ProductFeatureCode],
			S.[Name],
			S.[Value],
			S.[UnitOfMeasurementID])
	WHEN MATCHED THEN
		UPDATE SET T.[ProductID] = S.[ProductID], T.[ProductVariantID] = S.[ProductVariantID], T.[ProductFeatureCode] = S.[ProductFeatureCode], T.[Name] = S.[Name], T.[Value] = S.[Value], T.[UnitOfMeasurementID] = S.[UnitOfMeasurementID];

DROP TABLE #_TEMPPRODUCTFEATURES

COMMIT TRAN
