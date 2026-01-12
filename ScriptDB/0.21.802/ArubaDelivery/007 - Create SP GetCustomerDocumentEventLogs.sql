USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentLogs')
    DROP PROCEDURE [dbo].[GetCustomerDocumentLogs]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentLogs]
(
	@CustomerDocumentId INT,
    @EventTypeIds VARCHAR(MAX) = NULL
)
AS
BEGIN
  
    IF 1 = 2
    BEGIN
		SELECT
            CAST(NULL AS INT) AS ServiceCustomerDocumentLogId,            
            CAST(NULL AS INT) AS ServiceCustomerDocumentLogEventTypeId,
            CAST(NULL AS INT) AS ServiceCustomerDocumentId,
			CAST(NULL AS NVARCHAR(150)) AS Username,
            CAST(NULL AS DATETIME) AS EventDateOnUtc,
            CAST(NULL AS NVARCHAR(255)) AS Description              
        END   

    DECLARE @EventLogTypes TABLE
    (
      EventTypeId INT
    )
    INSERT INTO @EventLogTypes (EventTypeId) (SELECT * FROM [dbo].[fn_SplitString](@EventTypeIds, ','))

    SELECT
        ServiceCustomerDocumentLogId,
        ServiceCustomerDocumentLogEventTypeId,
        ServiceCustomerDocumentId,
        Username,
        EventDateOnUtc,
        Description
    FROM ServiceCustomerDocumentLogs
    WHERE
        (@EventTypeIds IS NULL OR ServiceCustomerDocumentLogEventTypeId IN (SELECT EventTypeId FROM @EventLogTypes))
           AND ServiceCustomerDocumentId = @CustomerDocumentId		
    
END