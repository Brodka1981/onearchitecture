USE [ArubaCommSys]
GO

DECLARE 
@_PRODUCTCODE_SPIDMINORI VARCHAR(50) = 'SPID_IDENTITY_UNDERAGE',
@_TECHNORAILARTICLEID_SPIDMINORI INT = 5857,
@_PRODUCTID_SPIDMINORI INT

BEGIN TRAN

SELECT @_PRODUCTID_SPIDMINORI = ProductID FROM COMM_Products WHERE ProductCode = @_PRODUCTCODE_SPIDMINORI

CREATE TABLE #_TEMPPRODUCTTECHNORAILSINGLEMAPPINGS
(
    [MappingTypeID] INT,
	[ProductID] INT,
	[TechnorailID] INT,
	[IDVarianteArticolo_Technorail] INT NULL
)

INSERT INTO #_TEMPPRODUCTTECHNORAILSINGLEMAPPINGS
VALUES (1, @_PRODUCTID_SPIDMINORI, @_TECHNORAILARTICLEID_SPIDMINORI, NULL)

--//////--- Inserimento o aggiornamento mapping --//////--- 
MERGE [dbo].[COMM_ProductTechnorailSingleMappings] AS T
	USING  #_TEMPPRODUCTTECHNORAILSINGLEMAPPINGS AS S
	ON S.[ProductID] = T.[ProductID]
    AND S.[MappingTypeID] = T.[MappingTypeID]
	WHEN NOT MATCHED THEN
		INSERT (
            [MappingTypeID],
			[ProductID],
			[TechnorailID],
			[IDVarianteArticolo_Technorail])
		VALUES (
            S.[MappingTypeID],
			S.[ProductID],
			S.[TechnorailID], 
			S.[IDVarianteArticolo_Technorail])
	WHEN MATCHED THEN
		UPDATE SET T.[MappingTypeID] = S.[MappingTypeID], T.[ProductID] = S.[ProductID], T.[TechnorailID] = S.[TechnorailID], T.[IDVarianteArticolo_Technorail] = S.[IDVarianteArticolo_Technorail];

DROP TABLE #_TEMPPRODUCTTECHNORAILSINGLEMAPPINGS

COMMIT TRAN
