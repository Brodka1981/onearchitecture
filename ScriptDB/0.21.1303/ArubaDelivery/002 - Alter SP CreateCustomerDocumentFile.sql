USE [ArubaDelivery]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF EXISTS (SELECT 1 FROM sys.objects WHERE [type] = 'P' AND [name] = 'CreateCustomerDocumentFile')
    DROP PROCEDURE [dbo].[CreateCustomerDocumentFile]
GO


CREATE PROCEDURE [dbo].[CreateCustomerDocumentFile]
(
    @ServiceCustomerDocumentId INT,
	@SourceFileName NVARCHAR(255),
	@RepositoryFileName NVARCHAR(255),
    @ServiceCustomerDocumentFileTypeId INT,
	@CustomerDocumentFileId INT OUTPUT	
)
AS
BEGIN

	INSERT INTO ServiceCustomerDocumentFiles (
        ServiceCustomerDocumentId,
		SourceFileName,
		RepositoryFileName,
        ServiceCustomerDocumentFileTypeId
    )
    VALUES (
		@ServiceCustomerDocumentId,
	    @SourceFileName,
	    @RepositoryFileName,
        @ServiceCustomerDocumentFileTypeId
    )

	SELECT @CustomerDocumentFileId = SCOPE_IDENTITY();
END
 