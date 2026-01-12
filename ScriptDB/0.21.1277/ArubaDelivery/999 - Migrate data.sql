USE ArubaDelivery

CREATE TABLE #CustomerDocumentLogsCL
(
   CustomerDocumentId INT NOT NULL,
   CustomerDocumentLogId INT NOT NULL
)
CREATE CLUSTERED INDEX ix_tempIndexCL ON #CustomerDocumentLogsCL (CustomerDocumentId)

CREATE TABLE #CustomerDocumentLogsU
(
   CustomerDocumentId INT NOT NULL,
   UpdatedDate DateTime NOT NULL
)
CREATE CLUSTERED INDEX ix_tempIndexU ON #CustomerDocumentLogsU (CustomerDocumentId)

CREATE TABLE #CustomerDocumentLogsV
(
   CustomerDocumentId INT NOT NULL,
   ValidatedDate DateTime NOT NULL
)
CREATE CLUSTERED INDEX ix_tempIndexV ON #CustomerDocumentLogsV (CustomerDocumentId)

--Retrieve Username and create date to temp table
INSERT INTO #CustomerDocumentLogsCL (CustomerDocumentId,CustomerDocumentLogId)
  SELECT 
    ServiceCustomerDocumentId,
    MAX(ServiceCustomerDocumentLogId)
  FROM ServiceCustomerDocumentLogs
  WHERE ServiceCustomerDocumentLogEventTypeId = 1
  GROUP BY ServiceCustomerDocumentId

--Retrieve Last update date
INSERT INTO #CustomerDocumentLogsU (CustomerDocumentId,UpdatedDate)
  SELECT 
    ServiceCustomerDocumentId,
    MAX(EventDateOnUtc)
  FROM ServiceCustomerDocumentLogs
  WHERE ServiceCustomerDocumentLogEventTypeId IN (1,5,7,8,9)
  GROUP BY ServiceCustomerDocumentId

--Retrieve validate date
INSERT INTO #CustomerDocumentLogsV (CustomerDocumentId,ValidatedDate)
  SELECT 
    ServiceCustomerDocumentId,
    MAX(EventDateOnUtc)
  FROM ServiceCustomerDocumentLogs
  WHERE ServiceCustomerDocumentLogEventTypeId = 5 AND [Description] like '%valid'
  GROUP BY ServiceCustomerDocumentId

--Update Username and CreateDate
UPDATE SCD
SET CreatedOnUtc = SCDL.EventDateOnUtc, Login = SCDL.Username 
FROM ServiceCustomerDocuments SCD
JOIN #CustomerDocumentLogsCL CDL ON SCD.ServiceCustomerDocumentId = CDL.CustomerDocumentId
JOIN ServiceCustomerDocumentLogs SCDL ON CDL.CustomerDocumentLogId = SCDL.ServiceCustomerDocumentLogId
WHERE SCD.CreatedOnUtc IS NULL AND SCD.Login IS NULL

--Update UpdateDate
UPDATE SCD
SET ModifiedOnUtc = CDL.UpdatedDate 
FROM ServiceCustomerDocuments SCD
JOIN #CustomerDocumentLogsU CDL ON SCD.ServiceCustomerDocumentId = CDL.CustomerDocumentId
WHERE SCD.ModifiedOnUtc IS NULL

--Update ValidateDate
UPDATE SCD
SET SCD.ValidatedOnUtc = CDL.ValidatedDate 
FROM ServiceCustomerDocuments SCD
JOIN #CustomerDocumentLogsV CDL ON SCD.ServiceCustomerDocumentId = CDL.CustomerDocumentId
WHERE SCD.ValidatedOnUtc IS NULL

DROP TABLE #CustomerDocumentLogsCL
DROP TABLE #CustomerDocumentLogsU
DROP TABLE #CustomerDocumentLogsV