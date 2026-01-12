USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetIncompletCustomerDocuments')
    DROP PROCEDURE [dbo].[GetIncompletCustomerDocuments]
GO

CREATE PROCEDURE [dbo].[GetIncompletCustomerDocuments]
(
	@InactiveInDays INT
)
AS
BEGIN   

    IF 1 = 2
    BEGIN
		SELECT
            CAST(NULL AS INT) AS ServiceCustomerDocumentId,
            CAST(NULL AS INT) AS ServiceId,
            CAST(NULL AS INT) AS OrderId
    END

    DECLARE @CustomerDocuments TABLE
	(
		ServiceCustomerDocumentId INT,
		ServiceId INT,
		OrderId INT
	)

    INSERT INTO @CustomerDocuments (ServiceCustomerDocumentId) 
	(
		SELECT 
			T.ServiceCustomerDocumentId
		FROM
			(SELECT
				scd.ServiceCustomerDocumentId,
				(SELECT 
					TOP 1 scdl.EventDateOnUtc 
					FROM ServiceCustomerDocumentLogs scdl 
					WHERE scdl.ServiceCustomerDocumentId = scd.ServiceCustomerDocumentId AND scdl.ServiceCustomerDocumentLogEventTypeId IN (1,5)
					ORDER BY scdl.ServiceCustomerDocumentLogId DESC) as UpdatedOnUtc	
				FROM ServiceCustomerDocuments scd
				WHERE scd.ServiceCustomerDocumentStatusId IN (1,4,5) 
					AND scd.ServiceCustomerDocumentId NOT IN (SELECT ServiceCustomerDocumentId FROM ServiceCustomerDocumentRelatedServices)) as T
			WHERE DATEADD(day,@InactiveInDays,T.UpdatedOnUtc) < GETUTCDATE()
	 )

	 INSERT INTO @CustomerDocuments (ServiceCustomerDocumentId, ServiceId, OrderID) 
	 (
		SELECT
			SCDRS.ServiceCustomerDocumentId, FS.ServiceId, S.OrderID
		FROM FiberServices FS
		JOIN Services S ON FS.ServiceId = S.ServiceId
		JOIN ServiceCustomerDocumentRelatedServices SCDRS ON SCDRS.ServiceId = FS.ServiceId AND SCDRS.ServiceTypeId = 38  
        JOIN ServiceCustomerDocuments SCD ON SCDRS.ServiceCustomerDocumentId = SCD.ServiceCustomerDocumentId
		WHERE
			FS.ConnectivityServiceStatusId IN (3,4) AND SCD.ServiceCustomerDocumentStatusId = 3
			AND SCDRS.ServiceCustomerDocumentId NOT IN (
				SELECT SCDRS2.ServiceCustomerDocumentId 
				FROM ServiceCustomerDocumentRelatedServices SCDRS2
				WHERE SCDRS.ServiceCustomerDocumentId = SCDRS2.ServiceCustomerDocumentId AND SCDRS.ServiceId != SCDRS2.ServiceId  
			)
	 )
	 
	 SELECT 
		ServiceCustomerDocumentId,
		ServiceId,
		OrderID 
	FROM @CustomerDocuments

END

