USE [ArubaCommSys]
GO

DECLARE 
@_PRODUCTCODE_SPIDPROFESSIONAL VARCHAR(50) = 'SPID_IDENTITY_PROFESSIONAL',
@_TECHNORAILARTICLEID_SPIDPROFESSIONAL INT = 5678,
@_PRODUCTID_SPIDPROFESSIONAL INT

BEGIN TRAN

SELECT @_PRODUCTID_SPIDPROFESSIONAL = ProductID FROM COMM_Products WHERE ProductCode = @_PRODUCTCODE_SPIDPROFESSIONAL

CREATE TABLE #_TEMPPRODUCTTECHNORAILSINGLEMAPPINGS
(
    [MappingTypeID] INT,
	[ProductID] INT,
	[TechnorailID] INT,
	[IDVarianteArticolo_Technorail] INT NULL
)

INSERT INTO #_TEMPPRODUCTTECHNORAILSINGLEMAPPINGS
VALUES (1, @_PRODUCTID_SPIDPROFESSIONAL, @_TECHNORAILARTICLEID_SPIDPROFESSIONAL, NULL)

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
