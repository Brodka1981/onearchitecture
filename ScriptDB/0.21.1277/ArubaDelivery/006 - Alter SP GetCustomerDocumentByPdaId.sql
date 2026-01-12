USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'GetCustomerDocumentByPdaId')
    DROP PROCEDURE [dbo].[GetCustomerDocumentByPdaId]
GO

CREATE PROCEDURE [dbo].[GetCustomerDocumentByPdaId]
(
	@PdaId varchar(255)
)
AS
BEGIN
  
    SELECT
		scd.ServiceCustomerDocumentId,
		scd.ServiceCustomerDocumentStatusId,
		scd.ServiceCustomerDocumentTypeId,	
		scd.Login as Username,
		scd.[Name],
		scd.Surname,	
		scd.IdentityDocumentNumber,
		scd.IssuingBody,
		scd.IssueDate,
		scd.ExpirationDateOnUtc,		
		scd.LoginId,
		scd.RejectionId,
		scd.CreatedOnUtc as UploadDateOnUtc,
		scd.ValidatedOnUtc as ValidationDateOnUtc,
        scd.ServiceCustomerDocumentConservationStatusId,
        scd.PdaId,
        scd.PdvId,
        scd.ConservationStatusUpdatedDateOnUtc

	FROM ServiceCustomerDocuments scd
	WHERE scd.PdaId = @PdaId

END