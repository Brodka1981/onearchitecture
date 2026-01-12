USE [ArubaDelivery]
GO

/****** Object:  StoredProcedure [dbo].[GetCustomerDocumentLogs]    Script Date: 09/07/2021 14:43:17 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF EXISTS ( SELECT * 
            FROM   sysobjects 
            WHERE  id = object_id(N'[dbo].[GetCustomerDocumentsControlReport]') 
                   and OBJECTPROPERTY(id, N'IsProcedure') = 1 )
DROP PROCEDURE GetCustomerDocumentsControlReport  
GO


CREATE PROCEDURE [dbo].[GetCustomerDocumentsControlReport]
(
	@InitialDate DATETIME,
    @EndDate DATETIME
)
AS
BEGIN
  
  SELECT
      [Username] as Utente
      ,convert(varchar, [EventDateOnUtc], 120) as Data
      ,[Description] as Descrizione
  FROM [ArubaDelivery].[dbo].[ServiceCustomerDocumentLogs] where ServiceCustomerDocumentLogEventTypeId = 5 
  and EventDateOnUtc >= @InitialDate
  and EventDateOnUtc < @EndDate
  and Username != 'system'
    
END
GO


