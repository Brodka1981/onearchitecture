BEGIN TRAN
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'GetPaymentFileTypes')
    DROP PROCEDURE dbo.[GetPaymentFileTypes]
GO

CREATE PROCEDURE [dbo].[GetPaymentFileTypes]
	@PaymentFileTypeID int = NULL
AS
BEGIN
	
	SET NOCOUNT ON;

SELECT [PaymentFileTypeID]
      ,[Description]
      ,[Extension]
      ,[MaxSize]
      ,[ImportPaymentProviderType]
  FROM [dbo].[COMM_PaymentFileType]
  WHERE (@PaymentFileTypeID IS NULL OR [PaymentFileTypeID] = @PaymentFileTypeID)

END

GO

COMMIT
GO