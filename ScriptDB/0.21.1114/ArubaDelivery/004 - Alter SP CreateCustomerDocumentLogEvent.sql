USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateCustomerDocumentLogEvent')
    DROP PROCEDURE [dbo].[CreateCustomerDocumentLogEvent]
GO

CREATE PROCEDURE [dbo].[CreateCustomerDocumentLogEvent]
(
    @CustomerDocumentId INT,	
    @EventTypeId INT,	
	@Username NVARCHAR(150),	
	@Description NVARCHAR(255),
    @Note NVARCHAR(255) = NULL
)
AS
BEGIN

    INSERT INTO ServiceCustomerDocumentLogs (
        ServiceCustomerDocumentId,  
        ServiceCustomerDocumentLogEventTypeId,      
        Username,
        EventDateOnUtc,
        Description,
        Note
    )
    VALUES (
        @CustomerDocumentId,    
        @EventTypeId,    
		@Username,
        GETUTCDATE(),
        @Description,
        @Note
    )	

END

